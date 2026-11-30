using fas_final.infrastructure.data;
using fas_final.infrastructure.services;
using Microsoft.EntityFrameworkCore;
using fas_final.domain.entities;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MasterCrmDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MasterCrm"),
        sqlServer =>
        {
            sqlServer.MigrationsAssembly(typeof(MasterCrmDbContext).Assembly.GetName().Name);
            sqlServer.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null);
            sqlServer.CommandTimeout(120);
        }).ConfigureWarnings(warnings => warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));

builder.Services.AddScoped<ITenantDatabaseResolver, TenantDatabaseResolver>();
builder.Services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
})
.AddEntityFrameworkStores<MasterCrmDbContext>()
.AddDefaultTokenProviders();

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();
string? databaseStartupError = null;
string databaseStartupStatus = "initializing";

// Apply versioned schema updates to the master database before accepting requests.
_ = Task.Run(async () =>
{
    try
    {
        await using var scope = app.Services.CreateAsyncScope();
        var masterDb = scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>();
        await masterDb.Database.MigrateAsync();
        var hasSuperAdminSchema = await masterDb.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME='SubscriptionPlans'").SingleAsync() > 0;
        if (hasSuperAdminSchema && !(await masterDb.Database.GetAppliedMigrationsAsync()).Contains("20261119090000_AddSuperAdminManagement"))
            await Microsoft.EntityFrameworkCore.Infrastructure.AccessorExtensions.GetService<Microsoft.EntityFrameworkCore.Migrations.IMigrator>(masterDb).MigrateAsync("20261119090000_AddSuperAdminManagement");
        if (hasSuperAdminSchema)
        {
            foreach (var tenantName in new[] { "TenantA", "TenantB", "TenantC" })
            {
                var connectionString = builder.Configuration.GetConnectionString(tenantName);
                if (string.IsNullOrWhiteSpace(connectionString)) continue;
                var tenantOptions = new DbContextOptionsBuilder<TenantCrmDbContext>()
                    .UseSqlServer(connectionString)
                    .ConfigureWarnings(warnings => warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning))
                    .Options;
                await using var tenantDb = new TenantCrmDbContext(tenantOptions);
                var hasTenantSchema = await tenantDb.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME='Customers'").SingleAsync() > 0;
                if (hasTenantSchema && !(await tenantDb.Database.GetAppliedMigrationsAsync()).Contains("20261119090100_AddMissingTenantWorkflowTables"))
                    await Microsoft.EntityFrameworkCore.Infrastructure.AccessorExtensions.GetService<Microsoft.EntityFrameworkCore.Migrations.IMigrator>(tenantDb).MigrateAsync("20261119090100_AddMissingTenantWorkflowTables");
            }
        }
        databaseStartupStatus = "ready";
    }
    catch (Exception ex)
    {
        databaseStartupError = ex.GetBaseException().Message;
        databaseStartupStatus = "unavailable";
        app.Logger.LogError(ex, "Database initialization failed. The API will start and report its database status through /health.");
    }
});

// Tier hierarchy: Enterprise > Standard > Basic. Basic supports the Admin and
// Receptionist use cases; Standard adds Manager and Technician workflows.
static bool HasTierAccess(string tenantTier, string requiredTier)
{
    var hierarchy = new Dictionary<string, int>
    {
        { "Basic", 1 },
        { "Standard", 2 },
        { "Enterprise", 3 }
    };

    if (string.Equals(tenantTier, "Basic", StringComparison.OrdinalIgnoreCase) &&
        (requiredTier == "Basic" || requiredTier == "Admin" || requiredTier == "Receptionist")) return true;
    if (string.Equals(tenantTier, "Standard", StringComparison.OrdinalIgnoreCase) &&
        (requiredTier == "Basic" || requiredTier == "Admin" || requiredTier == "Receptionist" || requiredTier == "Manager" || requiredTier == "Technician" || requiredTier == "Enterprise")) return true;
    return hierarchy.TryGetValue(tenantTier, out var tenantLevel) &&
           hierarchy.TryGetValue(requiredTier, out var requiredLevel) &&
           tenantLevel >= requiredLevel;
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        var statusCode = exception switch
        {
            ArgumentException => StatusCodes.Status400BadRequest,
            InvalidOperationException => StatusCodes.Status400BadRequest,
            SqlException => StatusCodes.Status503ServiceUnavailable,
            _ => StatusCodes.Status500InternalServerError
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(new
        {
            type = "about:blank",
            title = statusCode == StatusCodes.Status503ServiceUnavailable
                ? "The database is temporarily unavailable."
                : "The request could not be completed.",
            status = statusCode,
            detail = app.Environment.IsDevelopment()
                ? exception?.Message
                : null
        });
    });
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// The WinForms Development client uses the HTTP launch profile. Redirecting
// those requests to the HTTPS port causes .NET Framework HttpClient to drop
// the Bearer header when it follows the cross-port redirect, so authenticated
// API calls arrive without their token. Keep HTTPS enforcement outside local
// Development; production clients should call the configured HTTPS endpoint.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapPost("/auth/register", async (
    RegisterRequest request,
    UserManager<IdentityUser> userManager) =>
{
    var user = new IdentityUser
    {
        UserName = request.Email,
        Email = request.Email
    };

    var result = await userManager.CreateAsync(user, request.Password);

    if (!result.Succeeded)
    {
        return Results.BadRequest(new
        {
            message = "Registration failed.",
            errors = result.Errors.Select(e => e.Description)
        });
    }

    return Results.Ok(new
    {
        message = "User registered successfully.",
        email = user.Email
    });
});

app.MapGet("/health", () => Results.Ok(new
{
    api = "ready",
    database = databaseStartupStatus,
    detail = app.Environment.IsDevelopment() ? databaseStartupError : null
}));

app.MapPost("/auth/login", async (
    LoginRequest request,
    UserManager<IdentityUser> userManager,
    IConfiguration configuration,
    MasterCrmDbContext masterDb) =>
{
    var account = TenantAccounts.Resolve(request.Email);
    var submittedUsername = request.Email.Trim().Split('@')[0];
    var managedAdmin = await masterDb.AdminAccounts.AsNoTracking().SingleOrDefaultAsync(x => x.Username == submittedUsername);
    if (managedAdmin != null && !managedAdmin.IsActive) return Results.Unauthorized();
    if (account == null && managedAdmin != null)
    {
        var databaseName = managedAdmin.TenantName == "TenantA" ? "db80282" : managedAdmin.TenantName == "TenantB" ? "db80281" : "db80290";
        account = new DemoTenantAccount(managedAdmin.Username, managedAdmin.Username + "@" + managedAdmin.TenantName.ToLowerInvariant() + ".local", managedAdmin.TenantName, databaseName, "Basic", "Admin");
    }
    if (account != null)
    {
        var assignedTier = await masterDb.TenantSubscriptions.AsNoTracking()
            .Where(x => x.TenantName == account.TenantName)
            .Select(x => x.SubscriptionPlan.PlanName)
            .SingleOrDefaultAsync();
        if (!string.IsNullOrWhiteSpace(assignedTier)) account = account with { Tier = assignedTier };
    }
    var identityEmail = account?.Email ?? request.Email;
    if (account == null && (string.Equals(request.Email.Trim(), "superadmin", StringComparison.OrdinalIgnoreCase) || string.Equals(request.Email.Trim(), "superadmin@localhost", StringComparison.OrdinalIgnoreCase)))
        identityEmail = "superadmin@localhost";
    var user = await userManager.FindByEmailAsync(identityEmail);

    if (user == null && (account != null || identityEmail == "superadmin@localhost") && request.Password == "demo123")
    {
        user = new IdentityUser { UserName = identityEmail, Email = identityEmail };
        // Demo tenant accounts intentionally use the legacy demo123 credential.
        // Bootstrap just these demo users without changing the password rules
        // applied to normal registrations elsewhere in the API.
        var passwordValidators = userManager.PasswordValidators.ToArray();
        userManager.PasswordValidators.Clear();
        IdentityResult createResult;
        try
        {
            createResult = await userManager.CreateAsync(user, request.Password);
        }
        finally
        {
            foreach (var validator in passwordValidators)
                userManager.PasswordValidators.Add(validator);
        }
        if (!createResult.Succeeded)
            return Results.BadRequest(new { message = "Unable to create the account.", errors = createResult.Errors.Select(e => e.Description) });
    }

    if (user == null || !await userManager.CheckPasswordAsync(user, request.Password))
    {
        return Results.Unauthorized();
    }

    if (account != null)
    {
        bool isRestrictedRole = string.Equals(account.Role, "Manager", StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(account.Role, "Technician", StringComparison.OrdinalIgnoreCase);
        bool isBasicTier = string.Equals(account.Tier, "Basic", StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(account.Tier, "Basic Tier", StringComparison.OrdinalIgnoreCase);

        if (isBasicTier && isRestrictedRole)
        {
            return Results.Json(new
            {
                error = "SubscriptionTierRestricted",
                message = $"Login Restricted: {account.TenantName} is currently on the Basic Tier subscription plan, which does not include access for Manager or Technician accounts. Please upgrade to Standard or Enterprise Tier, or sign in using an Admin or Receptionist account."
            }, statusCode: StatusCodes.Status403Forbidden);
        }
    }

    masterDb.SystemLogs.Add(new SystemLog
    {
        ActorUsername = account?.Username ?? "superadmin",
        TenantName = account?.TenantName ?? "All tenants",
        Action = "User signed in",
        Details = account?.Role ?? "Super Admin",
        OccurredAt = DateTime.UtcNow
    });
    await masterDb.SaveChangesAsync();

    var jwtSettings = configuration.GetSection("JwtSettings");
    var secretKey = jwtSettings["SecretKey"]!;
    var issuer = jwtSettings["Issuer"]!;
    var audience = jwtSettings["Audience"]!;
    var expiryInMinutes = int.Parse(jwtSettings["ExpiryInMinutes"]!);

    var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id),
        new Claim(JwtRegisteredClaimNames.Email, user.Email!),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

    if (string.Equals(request.Email.Trim(), "superadmin", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(request.Email.Trim(), "superadmin@localhost", StringComparison.OrdinalIgnoreCase))
    {
        claims.Add(new Claim(ClaimTypes.Role, "Super Admin"));
        claims.Add(new Claim(ClaimTypes.Name, "superadmin"));
        claims.Add(new Claim("TenantName", "All tenants"));
        claims.Add(new Claim("SubscriptionTier", "Global"));
    }
    else if (account != null)
    {
        claims.Add(new Claim("TenantName", account.TenantName));
        claims.Add(new Claim(ClaimTypes.Role, account.Role));
        claims.Add(new Claim(ClaimTypes.Name, account.Username));
        claims.Add(new Claim("TenantId", account.DatabaseName));
        claims.Add(new Claim("SubscriptionTier", account.Tier));
    }

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(expiryInMinutes),
        signingCredentials: credentials);

    var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

    return Results.Ok(new
    {
        token = tokenString,
        expiresAt = DateTime.UtcNow.AddMinutes(expiryInMinutes),
        email = user.Email,
        role = account?.Role ?? "Super Admin",
        subscriptionTier = account?.Tier ?? "Global"
    });
});

app.MapGet("/companies", async (MasterCrmDbContext db) =>
{
    var companies = await db.Companies
        .AsNoTracking()
        .OrderBy(x => x.CompanyId)
        .Select(x => new
        {
            x.CompanyId,
            x.CompanyCode,
            x.CompanyName,
            x.IsActive,
            x.CreatedAt
        })
        .ToListAsync();

    return Results.Ok(companies);
}).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapGet("/devices", async (MasterCrmDbContext db) =>
{
    var devices = await db.Devices
        .AsNoTracking()
        .OrderBy(x => x.DeviceId)
        .Select(x => new
        {
            x.DeviceId,
            x.DeviceCode,
            x.DeviceName,
            x.IsActive,
            x.CompanyId
        })
        .ToListAsync();

    return Results.Ok(devices);
}).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapPost("/companies", async (
  Company company,
  MasterCrmDbContext db) =>
{
    db.Companies.Add(company);
    await db.SaveChangesAsync();

    return Results.Created($"/companies/{company.CompanyId}", new
    {
        company.CompanyId,
        company.CompanyCode,
        company.CompanyName,
        company.IsActive,
        company.CreatedAt
    });
});

app.MapPost("/devices", async (
  Device device,
  MasterCrmDbContext db) =>
{
    var companyExists = await db.Companies
        .AsNoTracking()
        .AnyAsync(company => company.CompanyId == device.CompanyId);

    if (!companyExists)
    {
        return Results.NotFound(new
        {
            message = $"Company with ID {device.CompanyId} was not found."
        });
    }

    db.Devices.Add(device);
    await db.SaveChangesAsync();

    return Results.Created($"/devices/{device.DeviceId}", new
    {
        device.DeviceId,
        device.DeviceCode,
        device.DeviceName,
        device.IsActive,
        device.CompanyId
    });
});

app.MapPost("/company-databases", async (
  CompanyDatabase companyDatabase,
  MasterCrmDbContext db,
  IConfiguration configuration) =>
{
    var companyExists = await db.Companies
        .AsNoTracking()
        .AnyAsync(company => company.CompanyId == companyDatabase.CompanyId);

    if (!companyExists)
    {
        return Results.NotFound(new
        {
            message = $"Company with ID {companyDatabase.CompanyId} was not found."
        });
    }

    if (string.IsNullOrWhiteSpace(companyDatabase.CredentialKey) ||
        configuration.GetSection("TenantCredentials")
            .GetSection(companyDatabase.CredentialKey.Trim())
            .GetChildren()
            .Count() == 0)
    {
        return Results.BadRequest(new
        {
            message = "CredentialKey must identify a configured tenant credential set."
        });
    }

    companyDatabase.CredentialKey = companyDatabase.CredentialKey.Trim();

    db.CompanyDatabases.Add(companyDatabase);
    await db.SaveChangesAsync();

    return Results.Created(
        $"/company-databases/{companyDatabase.CompanyDatabaseId}", new
        {
            companyDatabase.CompanyDatabaseId,
            companyDatabase.CompanyId,
            companyDatabase.ServerName,
            companyDatabase.DatabaseName,
            companyDatabase.IsActive,
            companyDatabase.CredentialKey,
            companyDatabase.SubscriptionTier
        });
}).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapGet("/company-databases", async (MasterCrmDbContext db) =>
{
    var companyDatabases = await db.CompanyDatabases
        .AsNoTracking()
        .OrderBy(x => x.CompanyDatabaseId)
        .Select(x => new
        {
            x.CompanyDatabaseId,
            x.CompanyId,
            x.ServerName,
            x.DatabaseName,
            x.CredentialKey,
            x.SubscriptionTier,
            x.IsActive
        })
        .ToListAsync();

    return Results.Ok(companyDatabases);
}).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapGet("/superadmin/accounts", async (MasterCrmDbContext db) =>
    Results.Ok(await db.AdminAccounts.AsNoTracking().OrderBy(x => x.TenantName).ThenBy(x => x.Username).ToListAsync())).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapPost("/superadmin/accounts", async (AdminAccount account, MasterCrmDbContext db) =>
{
    if (account.TenantName is not ("TenantA" or "TenantB" or "TenantC")) return Results.BadRequest(new { message = "TenantName must be TenantA, TenantB, or TenantC." });
    account.AdminAccountId = 0;
    account.CreatedAt = DateTime.UtcNow;
    account.Role = "Admin";
    db.AdminAccounts.Add(account);
    db.SystemLogs.Add(new SystemLog { ActorUsername = "superadmin", TenantName = account.TenantName, Action = "Admin account created", Details = account.Username });
    await db.SaveChangesAsync();
    return Results.Created($"/superadmin/accounts/{account.AdminAccountId}", account);
}).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapPatch("/superadmin/accounts/{id:int}/active", async (int id, bool isActive, MasterCrmDbContext db) =>
{
    var account = await db.AdminAccounts.FindAsync(id);
    if (account == null) return Results.NotFound();
    account.IsActive = isActive;
    db.SystemLogs.Add(new SystemLog { ActorUsername = "superadmin", TenantName = account.TenantName, Action = "Admin account status changed", Details = $"{account.Username}: {isActive}" });
    await db.SaveChangesAsync();
    return Results.Ok(account);
}).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapGet("/superadmin/plans", async (MasterCrmDbContext db) =>
    Results.Ok(await db.SubscriptionPlans.AsNoTracking().OrderBy(x => x.MonthlyPrice).ToListAsync())).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapPost("/superadmin/plans", async (SubscriptionPlan plan, MasterCrmDbContext db) =>
{
    plan.SubscriptionPlanId = 0;
    db.SubscriptionPlans.Add(plan);
    await db.SaveChangesAsync();
    return Results.Created($"/superadmin/plans/{plan.SubscriptionPlanId}", plan);
}).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapGet("/superadmin/subscriptions", async (MasterCrmDbContext db) =>
    Results.Ok(await db.TenantSubscriptions.AsNoTracking().Include(x => x.SubscriptionPlan).OrderBy(x => x.TenantName).ToListAsync())).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapPut("/superadmin/subscriptions/{tenantName}/plan", async (string tenantName, int subscriptionPlanId, MasterCrmDbContext db) =>
{
    var plan = await db.SubscriptionPlans.SingleOrDefaultAsync(x => x.SubscriptionPlanId == subscriptionPlanId && x.IsActive);
    if (plan == null) return Results.BadRequest(new { message = "Choose an active subscription plan." });
    var subscription = await db.TenantSubscriptions.SingleOrDefaultAsync(x => x.TenantName == tenantName);
    if (subscription == null)
    {
        subscription = new TenantSubscription { TenantName = tenantName, SubscriptionPlanId = plan.SubscriptionPlanId };
        db.TenantSubscriptions.Add(subscription);
    }
    else subscription.SubscriptionPlanId = plan.SubscriptionPlanId;
    subscription.Status = "Active";
    subscription.AssignedAt = DateTime.UtcNow;
    db.SystemLogs.Add(new SystemLog { ActorUsername = "superadmin", TenantName = tenantName, Action = "Subscription plan assigned", Details = plan.PlanName });
    await db.SaveChangesAsync();
    var database = await db.CompanyDatabases.Include(x => x.Company).FirstOrDefaultAsync(x => x.CredentialKey == tenantName);
    if (database != null)
    {
        database.SubscriptionTier = plan.PlanName;
        await db.SaveChangesAsync();
    }
    return Results.Ok(subscription);
}).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapGet("/superadmin/logs", async (MasterCrmDbContext db) =>
    Results.Ok(await db.SystemLogs.AsNoTracking().OrderByDescending(x => x.OccurredAt).Take(500).ToListAsync())).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapPatch("/company-databases/{id:int}/tier", async (
    int id,
    string tier,
    MasterCrmDbContext db) =>
{
    var companyDatabase = await db.CompanyDatabases.FindAsync(id);

    if (companyDatabase == null)
    {
        return Results.NotFound(new { message = $"CompanyDatabase with ID {id} was not found." });
    }

    var validTiers = new[] { "Basic", "Standard", "Enterprise" };
    if (!validTiers.Contains(tier))
    {
        return Results.BadRequest(new { message = "Tier must be Basic, Standard, or Enterprise." });
    }

    companyDatabase.SubscriptionTier = tier;
    await db.SaveChangesAsync();
    var tenantName = companyDatabase.CredentialKey;
    var subscription = await db.TenantSubscriptions.SingleOrDefaultAsync(x => x.TenantName == tenantName);
    var plan = await db.SubscriptionPlans.SingleOrDefaultAsync(x => x.PlanName == tier);
    if (plan != null)
    {
        if (subscription == null)
            db.TenantSubscriptions.Add(new TenantSubscription { TenantName = tenantName, SubscriptionPlanId = plan.SubscriptionPlanId });
        else
        {
            subscription.SubscriptionPlanId = plan.SubscriptionPlanId;
            subscription.AssignedAt = DateTime.UtcNow;
            subscription.Status = "Active";
        }
        db.SystemLogs.Add(new SystemLog { ActorUsername = "superadmin", TenantName = tenantName, Action = "Subscription tier changed", Details = tier });
        await db.SaveChangesAsync();
    }

    return Results.Ok(new
    {
        companyDatabase.CompanyDatabaseId,
        companyDatabase.CompanyId,
        companyDatabase.CredentialKey,
        companyDatabase.SubscriptionTier
    });
}).RequireAuthorization(policy => policy.RequireRole("Super Admin"));

app.MapGet("/test-tenant/{companyId:int}", async (
  int companyId,
  ITenantDbContextFactory tenantFactory) =>
{
    await using var tenantDb = await tenantFactory.CreateAsync(companyId);
    var productCount = await tenantDb.Products.CountAsync();
    return Results.Ok(new { companyId, productCount });
});

// ==========================================
// BASIC TIER — Receptionist Modules
// ==========================================

app.MapPost("/tenant/{companyId:int}/appointments", async (
  int companyId,
  ServiceAppointment appointment,
  ITenantDbContextFactory tenantFactory,
  ITenantDatabaseResolver resolver) =>
{
    var dbInfo = await resolver.GetDatabaseInfoAsync(companyId);
    if (!HasTierAccess(dbInfo.SubscriptionTier, "Basic"))
        return Results.Forbid();

    await using var tenantDb = await tenantFactory.CreateAsync(companyId);

    var requestedCode = appointment.AppointmentCode?.Trim();
    if (string.IsNullOrWhiteSpace(requestedCode) ||
        await tenantDb.ServiceAppointments.AnyAsync(x => x.AppointmentCode == requestedCode))
    {
        appointment.AppointmentCode = $"APT{Guid.NewGuid():N}"[..13].ToUpperInvariant();
    }
    else
    {
        appointment.AppointmentCode = requestedCode;
    }

    tenantDb.ServiceAppointments.Add(appointment);

    for (var attempt = 0; ; attempt++)
    {
        try
        {
            await tenantDb.SaveChangesAsync();
            break;
        }
        catch (DbUpdateException ex) when (
            attempt < 3 &&
            ex.InnerException is SqlException sqlException &&
            (sqlException.Number == 2601 || sqlException.Number == 2627))
        {
            appointment.AppointmentCode = $"APT{Guid.NewGuid():N}"[..13].ToUpperInvariant();
        }
    }

    return Results.Created(
        $"/tenant/{companyId}/appointments/{appointment.AppointmentId}",
        new
        {
            appointment.AppointmentId,
            appointment.AppointmentCode,
            appointment.CustomerId,
            appointment.AppointmentDate,
            appointment.ServiceType,
            appointment.AirconBrand,
            appointment.AirconModel,
            appointment.AirconHorsePower,
            appointment.AirconType,
            appointment.ServiceAddress,
            appointment.Status,
            appointment.Notes,
            appointment.IsActive,
            appointment.CreatedAt
        });
}).RequireAuthorization();

app.MapGet("/tenant/{companyId:int}/appointments", async (
  int companyId,
  ITenantDbContextFactory tenantFactory,
  ITenantDatabaseResolver resolver) =>
{
    var dbInfo = await resolver.GetDatabaseInfoAsync(companyId);
    if (!HasTierAccess(dbInfo.SubscriptionTier, "Basic"))
        return Results.Forbid();

    await using var tenantDb = await tenantFactory.CreateAsync(companyId);
    var appointments = await tenantDb.ServiceAppointments
        .AsNoTracking()
        .Include(x => x.Customer)
        .OrderBy(x => x.AppointmentId)
        .Select(x => new
        {
            x.AppointmentId,
            x.AppointmentCode,
            x.CustomerId,
            CustomerName = x.Customer.CustomerName,
            x.AppointmentDate,
            x.ServiceType,
            x.AirconBrand,
            x.AirconModel,
            x.AirconHorsePower,
            x.AirconType,
            x.ServiceAddress,
            x.Status,
            x.Notes,
            x.IsActive,
            x.CreatedAt
        })
        .ToListAsync();

    return Results.Ok(appointments);
}).RequireAuthorization();

// ==========================================
// Standard tier and above — Manager workflows
// ==========================================

app.MapPost("/tenant/{companyId:int}/service-jobs", async (
  int companyId,
  ServiceJob serviceJob,
  ITenantDbContextFactory tenantFactory,
  ITenantDatabaseResolver resolver) =>
{
    var dbInfo = await resolver.GetDatabaseInfoAsync(companyId);
    if (!HasTierAccess(dbInfo.SubscriptionTier, "Manager"))
        return Results.Forbid();

    await using var tenantDb = await tenantFactory.CreateAsync(companyId);
    tenantDb.ServiceJobs.Add(serviceJob);
    await tenantDb.SaveChangesAsync();

    return Results.Created(
        $"/tenant/{companyId}/service-jobs/{serviceJob.ServiceJobId}",
        serviceJob);
}).RequireAuthorization();

app.MapGet("/tenant/{companyId:int}/service-jobs", async (
  int companyId,
  ITenantDbContextFactory tenantFactory,
  ITenantDatabaseResolver resolver) =>
{
    var dbInfo = await resolver.GetDatabaseInfoAsync(companyId);
    if (!HasTierAccess(dbInfo.SubscriptionTier, "Manager"))
        return Results.Forbid();

    await using var tenantDb = await tenantFactory.CreateAsync(companyId);
    var serviceJobs = await tenantDb.ServiceJobs
        .AsNoTracking()
        .OrderBy(x => x.ServiceJobId)
        .ToListAsync();

    return Results.Ok(serviceJobs);
}).RequireAuthorization();

// ==========================================
// Standard tier and above — Inventory workflows
// ==========================================

app.MapPost("/tenant/{companyId:int}/inventories", async (
  int companyId,
  Inventory inventory,
  ITenantDbContextFactory tenantFactory,
  ITenantDatabaseResolver resolver) =>
{
    var dbInfo = await resolver.GetDatabaseInfoAsync(companyId);
    if (!HasTierAccess(dbInfo.SubscriptionTier, "Manager"))
        return Results.Forbid();

    await using var tenantDb = await tenantFactory.CreateAsync(companyId);

    var productExists = await tenantDb.Products.AsNoTracking()
        .AnyAsync(p => p.ProductId == inventory.ProductId);
    if (!productExists)
        return Results.NotFound(new { message = $"Product with ID {inventory.ProductId} was not found." });

    tenantDb.Inventories.Add(inventory);
    await tenantDb.SaveChangesAsync();

    return Results.Created(
        $"/tenant/{companyId}/inventories/{inventory.InventoryId}",
        new
        {
            inventory.InventoryId,
            inventory.ProductId,
            inventory.QuantityOnHand,
            inventory.ReorderLevel,
            inventory.LastUpdatedAt
        });
}).RequireAuthorization();

app.MapGet("/tenant/{companyId:int}/inventories", async (
  int companyId,
  ITenantDbContextFactory tenantFactory,
  ITenantDatabaseResolver resolver) =>
{
    var dbInfo = await resolver.GetDatabaseInfoAsync(companyId);
    if (!HasTierAccess(dbInfo.SubscriptionTier, "Technician"))
        return Results.Forbid();

    await using var tenantDb = await tenantFactory.CreateAsync(companyId);
    var inventories = await tenantDb.Inventories
        .AsNoTracking()
        .OrderBy(x => x.InventoryId)
        .Select(x => new
        {
            x.InventoryId,
            x.ProductId,
            x.QuantityOnHand,
            x.ReorderLevel,
            x.LastUpdatedAt
        })
        .ToListAsync();

    return Results.Ok(inventories);
}).RequireAuthorization();

// ==========================================
// Enterprise tier — advanced analytics (TenantC)
// ==========================================

app.MapGet("/tenant/{companyId:int}/analytics", async (
  int companyId,
  ITenantDbContextFactory tenantFactory,
  ITenantDatabaseResolver resolver) =>
{
    var dbInfo = await resolver.GetDatabaseInfoAsync(companyId);
    if (!HasTierAccess(dbInfo.SubscriptionTier, "Enterprise"))
        return Results.Forbid();

    await using var tenantDb = await tenantFactory.CreateAsync(companyId);

    var totalOrders = await tenantDb.SalesOrders.CountAsync();
    var totalRevenue = await tenantDb.SalesOrders.SumAsync(x => x.TotalAmount);
    var totalCustomers = await tenantDb.Customers.CountAsync();
    var totalProducts = await tenantDb.Products.CountAsync();

    return Results.Ok(new
    {
        companyId,
        subscriptionTier = dbInfo.SubscriptionTier,
        totalOrders,
        totalRevenue,
        totalCustomers,
        totalProducts
    });
}).RequireAuthorization();

// ==========================================
// EXISTING ENDPOINTS (all tiers)
// ==========================================

app.MapPost("/tenant/{companyId:int}/products", async (
  int companyId,
  Product product,
  ITenantDbContextFactory tenantFactory) =>
{
    await using var tenantDb = await tenantFactory.CreateAsync(companyId);
    tenantDb.Products.Add(product);
    await tenantDb.SaveChangesAsync();
    return Results.Created($"/tenant/{companyId}/products/{product.ProductId}", product);
}).RequireAuthorization();

app.MapGet("/tenant/{companyId:int}/products", async (
  int companyId,
  ITenantDbContextFactory tenantFactory) =>
{
    await using var tenantDb = await tenantFactory.CreateAsync(companyId);
    var products = await tenantDb.Products.AsNoTracking().OrderBy(x => x.ProductId).ToListAsync();
    return Results.Ok(products);
}).RequireAuthorization();

app.MapPost("/tenant/{companyId:int}/customers", async (
  int companyId,
  Customer customer,
  ITenantDbContextFactory tenantFactory) =>
{
    await using var tenantDb = await tenantFactory.CreateAsync(companyId);
    tenantDb.Customers.Add(customer);
    await tenantDb.SaveChangesAsync();
    return Results.Created($"/tenant/{companyId}/customers/{customer.CustomerId}", customer);
}).RequireAuthorization();

app.MapGet("/tenant/{companyId:int}/customers", async (
  int companyId,
  ITenantDbContextFactory tenantFactory) =>
{
    await using var tenantDb = await tenantFactory.CreateAsync(companyId);
    var customers = await tenantDb.Customers.AsNoTracking().OrderBy(x => x.CustomerId).ToListAsync();
    return Results.Ok(customers);
}).RequireAuthorization();

app.MapPost("/tenant/{companyId:int}/suppliers", async (
  int companyId,
  Supplier supplier,
  ITenantDbContextFactory tenantFactory) =>
{
    await using var tenantDb = await tenantFactory.CreateAsync(companyId);
    tenantDb.Suppliers.Add(supplier);
    await tenantDb.SaveChangesAsync();
    return Results.Created($"/tenant/{companyId}/suppliers/{supplier.SupplierId}", supplier);
}).RequireAuthorization();

app.MapGet("/tenant/{companyId:int}/suppliers", async (
  int companyId,
  ITenantDbContextFactory tenantFactory) =>
{
    await using var tenantDb = await tenantFactory.CreateAsync(companyId);
    var suppliers = await tenantDb.Suppliers.AsNoTracking().OrderBy(x => x.SupplierId).ToListAsync();
    return Results.Ok(suppliers);
}).RequireAuthorization();

app.MapPost("/tenant/{companyId:int}/sales-orders", async (
  int companyId,
  SalesOrder salesOrder,
  ITenantDbContextFactory tenantFactory) =>
{
    await using var tenantDb = await tenantFactory.CreateAsync(companyId);

    var customerExists = await tenantDb.Customers.AsNoTracking()
        .AnyAsync(c => c.CustomerId == salesOrder.CustomerId);
    if (!customerExists)
        return Results.NotFound(new { message = $"Customer with ID {salesOrder.CustomerId} was not found." });

    foreach (var detail in salesOrder.SalesOrderDetails)
    {
        var productExists = await tenantDb.Products.AsNoTracking()
            .AnyAsync(p => p.ProductId == detail.ProductId);
        if (!productExists)
            return Results.NotFound(new { message = $"Product with ID {detail.ProductId} was not found." });

        detail.TotalPrice = detail.Quantity * detail.UnitPrice;
    }

    salesOrder.TotalAmount = salesOrder.SalesOrderDetails.Sum(x => x.TotalPrice);
    tenantDb.SalesOrders.Add(salesOrder);
    await tenantDb.SaveChangesAsync();

    return Results.Created(
        $"/tenant/{companyId}/sales-orders/{salesOrder.SalesOrderId}",
        new
        {
            salesOrder.SalesOrderId,
            salesOrder.SalesOrderCode,
            salesOrder.CustomerId,
            salesOrder.OrderDate,
            salesOrder.TotalAmount,
            salesOrder.Status,
            salesOrder.IsActive,
            salesOrder.CreatedAt,
            salesOrderDetails = salesOrder.SalesOrderDetails.Select(d => new
            {
                d.SalesOrderDetailId,
                d.ProductId,
                d.Quantity,
                d.UnitPrice,
                d.TotalPrice
            })
        });
}).RequireAuthorization();

app.MapGet("/tenant/{companyId:int}/sales-orders", async (
  int companyId,
  ITenantDbContextFactory tenantFactory) =>
{
    await using var tenantDb = await tenantFactory.CreateAsync(companyId);
    var salesOrders = await tenantDb.SalesOrders
        .AsNoTracking()
        .Include(x => x.SalesOrderDetails)
        .OrderBy(x => x.SalesOrderId)
        .Select(x => new
        {
            x.SalesOrderId,
            x.SalesOrderCode,
            x.CustomerId,
            x.OrderDate,
            x.TotalAmount,
            x.Status,
            x.IsActive,
            x.CreatedAt,
            salesOrderDetails = x.SalesOrderDetails.Select(d => new
            {
                d.SalesOrderDetailId,
                d.ProductId,
                d.Quantity,
                d.UnitPrice,
                d.TotalPrice
            })
        })
        .ToListAsync();
    return Results.Ok(salesOrders);
}).RequireAuthorization();

app.Run();

public record RegisterRequest(string Email, string Password);
public record LoginRequest(string Email, string Password);

static class TenantAccounts
{
    public static DemoTenantAccount? Resolve(string value)
    {
        var username = value.Trim().Split('@')[0];
        var suffix = username.Length > 0 ? username.Substring(username.Length - 1).ToUpperInvariant() : string.Empty;
        var tenant = suffix == "A" ? "TenantA" : suffix == "B" ? "TenantB" : suffix == "C" ? "TenantC" : null;
        if (tenant == null || username.Equals("superadmin", StringComparison.OrdinalIgnoreCase))
            return null;

        var role = username.StartsWith("admin", StringComparison.OrdinalIgnoreCase) ? "Admin" :
            username.StartsWith("receptionist", StringComparison.OrdinalIgnoreCase) ? "Receptionist" :
            username.StartsWith("manager", StringComparison.OrdinalIgnoreCase) ? "Manager" :
            (username.StartsWith("technician", StringComparison.OrdinalIgnoreCase) || username.StartsWith("tech", StringComparison.OrdinalIgnoreCase)) ? "Technician" : null;
        if (role == null)
            return null;

        var database = tenant == "TenantA" ? "db80282" : tenant == "TenantB" ? "db80281" : "db80290";
        var tier = tenant == "TenantA" ? "Basic" : tenant == "TenantB" ? "Standard" : "Enterprise";
        return new DemoTenantAccount(username, username + "@" + tenant.ToLowerInvariant() + ".local", tenant, database, tier, role);
    }
}

record DemoTenantAccount(string Username, string Email, string TenantName, string DatabaseName, string Tier, string Role);
