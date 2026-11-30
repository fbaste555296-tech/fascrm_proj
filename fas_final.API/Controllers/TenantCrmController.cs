using fas_final.domain.entities;
using fas_final.infrastructure.data;
using fas_final.infrastructure.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace fas_final.API.Controllers;

[ApiController]
[Authorize]
[Route("api/tenant")]
public class TenantCrmController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly MasterCrmDbContext _masterDb;

    public TenantCrmController(
        ITenantDbContextFactory factory,
        UserManager<IdentityUser> userManager,
        MasterCrmDbContext masterDb)
    {
        _factory = factory;
        _userManager = userManager;
        _masterDb = masterDb;
    }

    private string TenantName => User.FindFirstValue("TenantName")
        ?? throw new UnauthorizedAccessException("The token does not contain a tenant claim.");

    private string SubscriptionTier => User.FindFirstValue("SubscriptionTier") ?? "Basic";

    private Task<TenantCrmDbContext> Db() => _factory.CreateForTenantAsync(TenantName);

    private async Task<Company?> GetTenantCompanyAsync()
    {
        var tenant = TenantName;
        var dbRecord = await _masterDb.CompanyDatabases
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x => x.CredentialKey == tenant || x.DatabaseName == tenant);
        if (dbRecord?.Company != null) return dbRecord.Company;

        return await _masterDb.Companies.FirstOrDefaultAsync(c =>
            c.CompanyCode == tenant || c.CompanyName.Contains(tenant));
    }

    private bool CheckTierAccess(string minimumTier)
    {
        if (string.Equals(SubscriptionTier, "Global", StringComparison.OrdinalIgnoreCase)) return true;
        if (string.Equals(SubscriptionTier, "Enterprise", StringComparison.OrdinalIgnoreCase)) return true;
        if (string.Equals(SubscriptionTier, "Standard", StringComparison.OrdinalIgnoreCase) &&
            (minimumTier == "Basic" || minimumTier == "Standard")) return true;
        if (string.Equals(SubscriptionTier, "Basic", StringComparison.OrdinalIgnoreCase) &&
            minimumTier == "Basic") return true;
        return false;
    }

    private async Task<bool> CheckManagerPermissionAsync(TenantCrmDbContext db, string moduleName, string action)
    {
        if (!User.IsInRole("Manager")) return true;

        var perm = await db.ManagerPermissions.AsNoTracking().FirstOrDefaultAsync(x => x.ModuleName == moduleName);
        if (perm == null) return true; // Default allowed if not explicitly restricted

        return action.ToLowerInvariant() switch
        {
            "create" => perm.CanCreate,
            "edit" => perm.CanEdit,
            "delete" => perm.CanDelete,
            _ => perm.CanView
        };
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        await using var db = await Db();
        return Ok(new
        {
            tenantName = TenantName,
            tier = SubscriptionTier,
            enabledModules = User.IsInRole("Admin") ? 7 : User.IsInRole("Receptionist") ? 7 : 1,
            totalCustomers = await db.Customers.CountAsync(),
            activeAppointments = await db.ServiceAppointments.CountAsync(x => x.Status != "Completed" && !x.Status.StartsWith("Cancel")),
            pendingInvoices = await db.Invoices.CountAsync(x => x.PaymentStatus == "Pending")
        });
    }

    [HttpGet("module-summary")]
    public IActionResult ModuleSummary() => Ok(new
    {
        enabledModules = User.IsInRole("Admin") ? 6 : User.IsInRole("Receptionist") ? 6 : 1,
        tier = SubscriptionTier
    });

    // =========================================================================
    // Cancellation Policy Management
    // =========================================================================
    [HttpGet("cancellation-policy")]
    public async Task<IActionResult> GetCancellationPolicy()
    {
        var company = await GetTenantCompanyAsync();
        return Ok(new
        {
            tenantName = TenantName,
            cutoffHours = company?.CancellationCutoffHours ?? 24,
            allowOverride = company?.AllowLateCancellationWithOverride ?? true,
            terms = company?.CancellationPolicyTerms ?? "Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override."
        });
    }

    [HttpPut("cancellation-policy")]
    [Authorize(Roles = "Admin,Super Admin")]
    public async Task<IActionResult> UpdateCancellationPolicy([FromBody] CancellationPolicyDto dto)
    {
        var company = await GetTenantCompanyAsync();
        if (company == null) return NotFound("Tenant company record not found in Master CRM.");

        company.CancellationCutoffHours = dto.CutoffHours;
        company.AllowLateCancellationWithOverride = dto.AllowOverride;
        if (!string.IsNullOrWhiteSpace(dto.Terms))
            company.CancellationPolicyTerms = dto.Terms;

        await _masterDb.SaveChangesAsync();
        return Ok(new
        {
            tenantName = TenantName,
            cutoffHours = company.CancellationCutoffHours,
            allowOverride = company.AllowLateCancellationWithOverride,
            terms = company.CancellationPolicyTerms
        });
    }

    // =========================================================================
    // Subscription & Tier Gating
    // =========================================================================
    [HttpGet("subscription")]
    public async Task<IActionResult> Subscription()
    {
        await using var db = await Db();
        var subscription = await db.Subscriptions.AsNoTracking().FirstOrDefaultAsync();
        if (subscription == null)
        {
            subscription = new Subscription { TenantName = TenantName, Tier = SubscriptionTier, Status = "Active" };
            db.Subscriptions.Add(subscription);
            await db.SaveChangesAsync();
        }
        return Ok(subscription);
    }

    [HttpGet("subscription/{id:int}")]
    public async Task<IActionResult> SubscriptionById(int id) { await using var db = await Db(); return await FindResult(await db.Subscriptions.FindAsync(id)); }
    [HttpPost("subscription")] public async Task<IActionResult> CreateSubscription(Subscription value) => await Add(value, "subscription", x => x.SubscriptionId);
    [HttpPut("subscription/{id:int}")] public async Task<IActionResult> UpdateSubscription(int id, Subscription value) => await Update(id, value, x => x.Subscriptions.FindAsync(id));
    [HttpDelete("subscription/{id:int}")] public async Task<IActionResult> DeleteSubscription(int id) => await Delete(id, x => x.Subscriptions.FindAsync(id));

    // =========================================================================
    // Rewards
    // =========================================================================
    [HttpGet("rewards")]
    public async Task<IActionResult> Rewards() => Ok(await (await Db()).LoyaltyRewards.AsNoTracking().ToListAsync());
    [HttpGet("rewards/{id:int}")] public async Task<IActionResult> Reward(int id) => await FindResult(await (await Db()).LoyaltyRewards.FindAsync(id));
    [HttpPost("rewards")] public async Task<IActionResult> CreateReward(LoyaltyReward value) => await Add(value, "rewards", x => x.RewardId);
    [HttpPut("rewards/{id:int}")] public async Task<IActionResult> UpdateReward(int id, LoyaltyReward value) => await Update(id, value, x => x.LoyaltyRewards.FindAsync(id));
    [HttpDelete("rewards/{id:int}")] public async Task<IActionResult> DeleteReward(int id) => await Delete(id, x => x.LoyaltyRewards.FindAsync(id));

    // =========================================================================
    // Technicians
    // =========================================================================
    [HttpGet("technicians")]
    public async Task<IActionResult> Technicians() => Ok(await (await Db()).Technicians.AsNoTracking().ToListAsync());
    [HttpGet("technicians/{id:int}")] public async Task<IActionResult> Technician(int id) => await FindResult(await (await Db()).Technicians.FindAsync(id));
    [HttpPost("technicians")] public async Task<IActionResult> CreateTechnician(Technician value) => await Add(value, "technicians", x => x.TechnicianId);
    [HttpPut("technicians/{id:int}")] public async Task<IActionResult> UpdateTechnician(int id, Technician value) => await Update(id, value, x => x.Technicians.FindAsync(id));
    [HttpDelete("technicians/{id:int}")] public async Task<IActionResult> DeleteTechnician(int id) => await Delete(id, x => x.Technicians.FindAsync(id));

    // =========================================================================
    // Branches
    // =========================================================================
    [HttpGet("branches")]
    public async Task<IActionResult> Branches() => Ok(await (await Db()).Branches.AsNoTracking().ToListAsync());
    [HttpGet("branches/{id:int}")] public async Task<IActionResult> Branch(int id) => await FindResult(await (await Db()).Branches.FindAsync(id));
    [HttpPost("branches")] public async Task<IActionResult> CreateBranch(Branch value) => await Add(value, "branches", x => x.BranchId);
    [HttpPut("branches/{id:int}")] public async Task<IActionResult> UpdateBranch(int id, Branch value) => await Update(id, value, x => x.Branches.FindAsync(id));
    [HttpDelete("branches/{id:int}")] public async Task<IActionResult> DeleteBranch(int id) => await Delete(id, x => x.Branches.FindAsync(id));

    // =========================================================================
    // Customers (CRUD for Receptionist & Admin)
    // =========================================================================
    [HttpGet("customers")]
    public async Task<IActionResult> Customers()
    {
        await using var db = await Db();
        return Ok(await db.Customers.AsNoTracking().Select(x => new CustomerDto(x.CustomerId, x.CustomerName, x.EmailAddress, x.ContactNumber, x.Address, x.IsActive, x.LoyaltyPoints, x.CreatedAt, x.SyncStatus, x.ClientGeneratedId)).ToListAsync());
    }

    [HttpGet("customers/{id:int}")]
    public async Task<IActionResult> Customer(int id)
    {
        await using var db = await Db();
        var x = await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.CustomerId == id);
        return x == null ? NotFound() : Ok(new CustomerDto(x.CustomerId, x.CustomerName, x.EmailAddress, x.ContactNumber, x.Address, x.IsActive, x.LoyaltyPoints, x.CreatedAt, x.SyncStatus, x.ClientGeneratedId));
    }

    [HttpPost("customers")]
    public async Task<IActionResult> CreateCustomer(CustomerDto value)
    {
        await using var db = await Db();
        var entity = new Customer
        {
            CustomerCode = "C-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            CustomerName = value.FullName,
            EmailAddress = value.Email,
            ContactNumber = value.Phone,
            Address = value.Address,
            LoyaltyPoints = value.LoyaltyPoints,
            IsActive = value.IsActive,
            SyncStatus = "Synced",
            ClientGeneratedId = value.ClientGeneratedId ?? Guid.NewGuid()
        };
        db.Customers.Add(entity);
        await db.SaveChangesAsync();
        return Created($"customers/{entity.CustomerId}", entity);
    }

    [HttpPut("customers/{id:int}")]
    public async Task<IActionResult> UpdateCustomer(int id, CustomerDto value)
    {
        await using var db = await Db();
        var entity = await db.Customers.FindAsync(id);
        if (entity == null) return NotFound();
        entity.CustomerName = value.FullName;
        entity.EmailAddress = value.Email;
        entity.ContactNumber = value.Phone;
        entity.Address = value.Address;
        entity.LoyaltyPoints = value.LoyaltyPoints;
        entity.IsActive = value.IsActive;
        entity.SyncStatus = "Synced";
        await db.SaveChangesAsync();
        return Ok(entity);
    }

    [HttpDelete("customers/{id:int}")]
    public async Task<IActionResult> DeleteCustomer(int id) => await Delete(id, x => x.Customers.FindAsync(id));

    // =========================================================================
    // Manager Permissions
    // =========================================================================
    [HttpGet("permissions")]
    public async Task<IActionResult> Permissions() => Ok(await (await Db()).ManagerPermissions.AsNoTracking().ToListAsync());
    [HttpGet("permissions/{id:int}")] public async Task<IActionResult> Permission(int id) => await FindResult(await (await Db()).ManagerPermissions.FindAsync(id));
    [HttpPost("permissions")] public async Task<IActionResult> CreatePermission(ManagerPermission value) => await Add(value, "permissions", x => x.PermissionId);
    [HttpPut("permissions/{id:int}")] public async Task<IActionResult> UpdatePermission(int id, ManagerPermission value) => await Update(id, value, x => x.ManagerPermissions.FindAsync(id));
    [HttpDelete("permissions/{id:int}")] public async Task<IActionResult> DeletePermission(int id) => await Delete(id, x => x.ManagerPermissions.FindAsync(id));

    // =========================================================================
    // Customer Inquiries
    // =========================================================================
    [HttpGet("inquiries")] public async Task<IActionResult> Inquiries() => Ok(await (await Db()).CustomerInquiries.AsNoTracking().ToListAsync());
    [HttpGet("inquiries/{id:int}")] public async Task<IActionResult> Inquiry(int id) => await FindResult(await (await Db()).CustomerInquiries.FindAsync(id));
    [HttpPost("inquiries")] public async Task<IActionResult> CreateInquiry(CustomerInquiry value) => await Add(value, "inquiries", x => x.InquiryId);
    [HttpPut("inquiries/{id:int}")] public async Task<IActionResult> UpdateInquiry(int id, CustomerInquiry value) => await Update(id, value, x => x.CustomerInquiries.FindAsync(id));
    [HttpDelete("inquiries/{id:int}")] public async Task<IActionResult> DeleteInquiry(int id) => await Delete(id, x => x.CustomerInquiries.FindAsync(id));

    // =========================================================================
    // Appointments Booking & Cancellation Policy Enforcement
    // =========================================================================
    [HttpGet("appointments")]
    public async Task<IActionResult> Appointments()
    {
        await using var db = await Db();
        var list = await db.ServiceAppointments.AsNoTracking()
            .OrderByDescending(x => x.AppointmentId)
            .Select(x => new AppointmentDto(
                x.AppointmentId,
                x.CustomerId,
                x.BranchId,
                x.TechnicianId,
                x.ServiceType,
                x.AppointmentDate,
                x.Notes,
                x.Status,
                x.CancellationCutoffHours,
                x.CancellationPolicyTerms,
                x.CancellationDeadline,
                x.CancelledAt,
                x.CancellationReason,
                x.IsLateCancellation,
                x.ManagerOverrideBy,
                x.SyncStatus,
                x.ClientGeneratedId))
            .ToListAsync();
        return Ok(list);
    }

    [HttpGet("appointments/{id:int}")]
    public async Task<IActionResult> Appointment(int id) => await FindResult(await (await Db()).ServiceAppointments.FindAsync(id));

    [HttpPost("appointments")]
    public async Task<IActionResult> CreateAppointment(AppointmentDto value)
    {
        await using var db = await Db();

        // 0. Service Type Core Validation
        string[] allowedServiceTypes = { "Installation", "Maintenance", "Repair" };
        if (string.IsNullOrWhiteSpace(value.ServiceType) || !allowedServiceTypes.Any(st => string.Equals(st, value.ServiceType.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return BadRequest(new { error = "InvalidServiceType", message = "Invalid Service Type. Supported types are: Installation, Maintenance, Repair." });
        }

        // 0b. Technician Specialty & Active Status Validation
        if (value.TechnicianId.HasValue && value.TechnicianId.Value > 0)
        {
            var tech = await db.Technicians.FindAsync(value.TechnicianId.Value);
            if (tech == null)
            {
                return BadRequest(new { error = "TechnicianNotFound", message = $"Technician #{value.TechnicianId.Value} does not exist in the active tenant." });
            }
            if (!string.Equals(tech.Status, "Active", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { error = "TechnicianInactive", message = $"Technician '{tech.FullName}' is not currently active." });
            }
            if (!string.Equals(tech.Specialization?.Trim(), value.ServiceType.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { error = "SpecialtyMismatch", message = $"Technician specialty mismatch: '{tech.FullName}' is specialized in '{tech.Specialization}', but appointment requested '{value.ServiceType}'." });
            }
        }

        // 1. Past Booking Check
        if (value.ScheduledDate < DateTime.UtcNow && value.ScheduledDate < DateTime.Now)
        {
            return BadRequest(new { error = "PastBookingRejected", message = "Appointments cannot be backdated or booked in the past." });
        }

        // 2. Minimum 1-Hour Lead Time Check
        var minLeadTimeUtc = DateTime.UtcNow.AddHours(1);
        var minLeadTimeLocal = DateTime.Now.AddHours(1);
        if (value.ScheduledDate < minLeadTimeUtc && value.ScheduledDate < minLeadTimeLocal)
        {
            return BadRequest(new { error = "LeadTimeRequired", message = $"Appointments must be scheduled at least 1 hour in advance from the current time. Minimum allowable time is {DateTime.Now.AddHours(1):yyyy-MM-dd HH:mm}." });
        }

        // 3. Double Booking Overlap Checks (60-minute window)
        if (value.TechnicianId.HasValue && value.TechnicianId.Value > 0)
        {
            var techAppointments = await db.ServiceAppointments.AsNoTracking()
                .Where(a => a.TechnicianId == value.TechnicianId.Value && a.Status != "Cancelled" && a.Status != "LateCancelled")
                .ToListAsync();

            var techOverlap = techAppointments.FirstOrDefault(a => Math.Abs((a.AppointmentDate - value.ScheduledDate).TotalMinutes) < 60);
            if (techOverlap != null)
            {
                return BadRequest(new { error = "DoubleBookingTechnician", message = $"Double booking conflict: Assigned technician already has an active appointment at {techOverlap.AppointmentDate:yyyy-MM-dd HH:mm}. Please choose a different technician or time slot at least 1 hour apart." });
            }
        }

        var custAppointments = await db.ServiceAppointments.AsNoTracking()
            .Where(a => a.CustomerId == value.CustomerId && a.Status != "Cancelled" && a.Status != "LateCancelled")
            .ToListAsync();

        var custOverlap = custAppointments.FirstOrDefault(a => Math.Abs((a.AppointmentDate - value.ScheduledDate).TotalMinutes) < 60);
        if (custOverlap != null)
        {
            return BadRequest(new { error = "DoubleBookingCustomer", message = $"Double booking conflict: Customer already has an active appointment scheduled at {custOverlap.AppointmentDate:yyyy-MM-dd HH:mm}. Please select a different time slot." });
        }

        var company = await GetTenantCompanyAsync();
        int cutoff = company?.CancellationCutoffHours ?? 24;
        string terms = company?.CancellationPolicyTerms ?? "Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.";

        var entity = ToAppointment(value);
        entity.CancellationCutoffHours = value.CancellationCutoffHours > 0 ? value.CancellationCutoffHours : cutoff;
        entity.CancellationPolicyTerms = !string.IsNullOrWhiteSpace(value.CancellationPolicyTerms) ? value.CancellationPolicyTerms : terms;
        entity.CancellationDeadline = entity.AppointmentDate.AddHours(-entity.CancellationCutoffHours);
        entity.SyncStatus = "Synced";
        entity.ClientGeneratedId = value.ClientGeneratedId ?? Guid.NewGuid();

        db.ServiceAppointments.Add(entity);
        await db.SaveChangesAsync();
        return Created($"appointments/{entity.AppointmentId}", entity);
    }

    [HttpPut("appointments/{id:int}")]
    public async Task<IActionResult> UpdateAppointment(int id, AppointmentDto value)
    {
        await using var db = await Db();
        var entity = await db.ServiceAppointments.FindAsync(id);
        if (entity == null) return NotFound();

        // 0. Service Type Core Validation
        string[] allowedServiceTypes = { "Installation", "Maintenance", "Repair" };
        if (string.IsNullOrWhiteSpace(value.ServiceType) || !allowedServiceTypes.Any(st => string.Equals(st, value.ServiceType.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return BadRequest(new { error = "InvalidServiceType", message = "Invalid Service Type. Supported types are: Installation, Maintenance, Repair." });
        }

        // 0b. Technician Specialty & Active Status Validation
        if (value.TechnicianId.HasValue && value.TechnicianId.Value > 0)
        {
            var tech = await db.Technicians.FindAsync(value.TechnicianId.Value);
            if (tech == null)
            {
                return BadRequest(new { error = "TechnicianNotFound", message = $"Technician #{value.TechnicianId.Value} does not exist in the active tenant." });
            }
            if (!string.Equals(tech.Status, "Active", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { error = "TechnicianInactive", message = $"Technician '{tech.FullName}' is not currently active." });
            }
            if (!string.Equals(tech.Specialization?.Trim(), value.ServiceType.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { error = "SpecialtyMismatch", message = $"Technician specialty mismatch: '{tech.FullName}' is specialized in '{tech.Specialization}', but appointment requested '{value.ServiceType}'." });
            }
        }

        bool isActiveBooking = !string.Equals(value.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                               !string.Equals(value.Status, "LateCancelled", StringComparison.OrdinalIgnoreCase) &&
                               !string.Equals(value.Status, "Completed", StringComparison.OrdinalIgnoreCase);

        if (isActiveBooking)
        {
            if (value.ScheduledDate < DateTime.UtcNow && value.ScheduledDate < DateTime.Now)
            {
                return BadRequest(new { error = "PastBookingRejected", message = "Active appointments cannot be backdated or booked in the past." });
            }

            var minLeadTimeUtc = DateTime.UtcNow.AddHours(1);
            var minLeadTimeLocal = DateTime.Now.AddHours(1);
            if (value.ScheduledDate < minLeadTimeUtc && value.ScheduledDate < minLeadTimeLocal)
            {
                return BadRequest(new { error = "LeadTimeRequired", message = $"Active appointments must be scheduled at least 1 hour in advance. Minimum allowable time is {DateTime.Now.AddHours(1):yyyy-MM-dd HH:mm}." });
            }
        }

        // Double Booking Overlap Checks (60-minute window)
        if (!string.Equals(value.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(value.Status, "LateCancelled", StringComparison.OrdinalIgnoreCase))
        {
            if (value.TechnicianId.HasValue && value.TechnicianId.Value > 0)
            {
                var techAppointments = await db.ServiceAppointments.AsNoTracking()
                    .Where(a => a.TechnicianId == value.TechnicianId.Value && a.AppointmentId != id && a.Status != "Cancelled" && a.Status != "LateCancelled")
                    .ToListAsync();

                var techOverlap = techAppointments.FirstOrDefault(a => Math.Abs((a.AppointmentDate - value.ScheduledDate).TotalMinutes) < 60);
                if (techOverlap != null)
                {
                    return BadRequest(new { error = "DoubleBookingTechnician", message = $"Double booking conflict: Assigned technician already has an active appointment at {techOverlap.AppointmentDate:yyyy-MM-dd HH:mm}." });
                }
            }

            var custAppointments = await db.ServiceAppointments.AsNoTracking()
                .Where(a => a.CustomerId == value.CustomerId && a.AppointmentId != id && a.Status != "Cancelled" && a.Status != "LateCancelled")
                .ToListAsync();

            var custOverlap = custAppointments.FirstOrDefault(a => Math.Abs((a.AppointmentDate - value.ScheduledDate).TotalMinutes) < 60);
            if (custOverlap != null)
            {
                return BadRequest(new { error = "DoubleBookingCustomer", message = $"Double booking conflict: Customer already has an active appointment scheduled at {custOverlap.AppointmentDate:yyyy-MM-dd HH:mm}." });
            }
        }

        entity.CustomerId = value.CustomerId;
        entity.BranchId = value.BranchId;
        entity.TechnicianId = value.TechnicianId;
        entity.ServiceType = value.ServiceType;
        entity.AppointmentDate = value.ScheduledDate;
        entity.Notes = value.Notes;
        entity.Status = value.Status;
        entity.CancellationDeadline = entity.AppointmentDate.AddHours(-entity.CancellationCutoffHours);
        entity.SyncStatus = "Synced";

        await db.SaveChangesAsync();
        return Ok(entity);
    }

    [HttpDelete("appointments/{id:int}")]
    public async Task<IActionResult> DeleteAppointment(int id) => await Delete(id, x => x.ServiceAppointments.FindAsync(id));

    [HttpPatch("appointments/{id:int}/status")]
    public async Task<IActionResult> UpdateAppointmentStatus(int id, StatusDto value)
    {
        await using var db = await Db();
        var entity = await db.ServiceAppointments.FindAsync(id);
        if (entity == null) return NotFound();

        if (string.Equals(value.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
        {
            var now = DateTime.UtcNow;
            var deadline = entity.CancellationDeadline ?? entity.AppointmentDate.AddHours(-entity.CancellationCutoffHours);
            bool isPastDeadline = now > deadline;

            if (isPastDeadline)
            {
                bool isManagerOrAdmin = User.IsInRole("Admin") || User.IsInRole("Manager") || User.IsInRole("Super Admin");
                if (!isManagerOrAdmin && !value.OverrideLate)
                {
                    return BadRequest(new
                    {
                        error = "LateCancellationBlocked",
                        message = $"Cancellation cutoff deadline has passed ({deadline:yyyy-MM-dd HH:mm UTC}). Late cancellation requires Manager or Admin override.",
                        deadline,
                        requiresOverride = true
                    });
                }

                entity.Status = "LateCancelled";
                entity.IsLateCancellation = true;
                entity.ManagerOverrideBy = User.Identity?.Name ?? "ManagerOverride";
                entity.CancelledAt = now;
                entity.CancellationReason = value.Reason ?? "Late cancellation override";
            }
            else
            {
                entity.Status = "Cancelled";
                entity.IsLateCancellation = false;
                entity.CancelledAt = now;
                entity.CancellationReason = value.Reason ?? "Standard cancellation";
            }
        }
        else
        {
            entity.Status = value.Status;
        }

        await db.SaveChangesAsync();
        return Ok(entity);
    }

    [HttpPost("appointments/{id:int}/cancel")]
    public async Task<IActionResult> CancelAppointment(int id, [FromBody] CancelAppointmentDto req)
    {
        await using var db = await Db();
        var entity = await db.ServiceAppointments.FindAsync(id);
        if (entity == null) return NotFound();

        var now = DateTime.UtcNow;
        var deadline = entity.CancellationDeadline ?? entity.AppointmentDate.AddHours(-entity.CancellationCutoffHours);
        bool isPastDeadline = now > deadline;

        if (isPastDeadline)
        {
            bool isManagerOrAdmin = User.IsInRole("Admin") || User.IsInRole("Manager") || User.IsInRole("Super Admin");
            if (!isManagerOrAdmin && !req.OverrideLate)
            {
                return BadRequest(new
                {
                    error = "LateCancellationBlocked",
                    message = $"Cancellation cutoff deadline has passed ({deadline:yyyy-MM-dd HH:mm UTC}). Late cancellation requires Manager or Admin override.",
                    deadline,
                    cutoffHours = entity.CancellationCutoffHours,
                    requiresOverride = true
                });
            }

            entity.Status = "LateCancelled";
            entity.IsLateCancellation = true;
            entity.ManagerOverrideBy = !string.IsNullOrWhiteSpace(req.OverrideBy) ? req.OverrideBy : (User.Identity?.Name ?? "ManagerOverride");
            entity.CancelledAt = now;
            entity.CancellationReason = req.Reason ?? "Late cancellation override";
        }
        else
        {
            entity.Status = "Cancelled";
            entity.IsLateCancellation = false;
            entity.CancelledAt = now;
            entity.CancellationReason = req.Reason ?? "Standard cancellation";
        }

        await db.SaveChangesAsync();
        return Ok(entity);
    }

    // =========================================================================
    // Invoices & Billing (Tax deducted on payment, not added)
    // =========================================================================
    [HttpGet("invoices")] public async Task<IActionResult> Invoices() => Ok(await (await Db()).Invoices.AsNoTracking().ToListAsync());
    [HttpGet("invoices/{id:int}")] public async Task<IActionResult> Invoice(int id) => await FindResult(await (await Db()).Invoices.FindAsync(id));
    [HttpPost("invoices")] public async Task<IActionResult> CreateInvoice(Invoice value) => await Add(value, "invoices", x => x.InvoiceId);
    [HttpPut("invoices/{id:int}")] public async Task<IActionResult> UpdateInvoice(int id, Invoice value) => await Update(id, value, x => x.Invoices.FindAsync(id));
    [HttpDelete("invoices/{id:int}")] public async Task<IActionResult> DeleteInvoice(int id) => await Delete(id, x => x.Invoices.FindAsync(id));

    // =========================================================================
    // Notifications (Email only)
    // =========================================================================
    [HttpGet("notifications")] public async Task<IActionResult> Notifications() => Ok(await (await Db()).CustomerNotifications.AsNoTracking().ToListAsync());
    [HttpGet("notifications/{id:int}")] public async Task<IActionResult> Notification(int id) => await FindResult(await (await Db()).CustomerNotifications.FindAsync(id));
    [HttpPost("notifications")] public async Task<IActionResult> CreateNotification(CustomerNotification value) => await Add(value, "notifications", x => x.NotificationId);
    [HttpPut("notifications/{id:int}")] public async Task<IActionResult> UpdateNotification(int id, CustomerNotification value) => await Update(id, value, x => x.CustomerNotifications.FindAsync(id));
    [HttpDelete("notifications/{id:int}")] public async Task<IActionResult> DeleteNotification(int id) => await Delete(id, x => x.CustomerNotifications.FindAsync(id));

    // =========================================================================
    // Feedback
    // =========================================================================
    [HttpGet("feedback")] public async Task<IActionResult> Feedback() => Ok(await (await Db()).CustomerFeedback.AsNoTracking().ToListAsync());
    [HttpGet("feedback/{id:int}")] public async Task<IActionResult> FeedbackItem(int id) => await FindResult(await (await Db()).CustomerFeedback.FindAsync(id));
    [HttpPost("feedback")] public async Task<IActionResult> CreateFeedback(CustomerFeedback value) => await Add(value, "feedback", x => x.FeedbackId);
    [HttpPut("feedback/{id:int}")] public async Task<IActionResult> UpdateFeedback(int id, CustomerFeedback value) => await Update(id, value, x => x.CustomerFeedback.FindAsync(id));
    [HttpDelete("feedback/{id:int}")] public async Task<IActionResult> DeleteFeedback(int id) => await Delete(id, x => x.CustomerFeedback.FindAsync(id));

    // =========================================================================
    // Hybrid Persistence Offline Sync Endpoint
    // =========================================================================
    [HttpPost("sync")]
    public async Task<IActionResult> SyncBatch([FromBody] SyncBatchDto batch)
    {
        await using var db = await Db();
        int syncedAppts = 0;
        int syncedCusts = 0;

        if (batch.Customers != null)
        {
            foreach (var c in batch.Customers)
            {
                var existing = c.ClientGeneratedId.HasValue
                    ? await db.Customers.FirstOrDefaultAsync(x => x.ClientGeneratedId == c.ClientGeneratedId)
                    : null;
                if (existing != null)
                {
                    existing.CustomerName = c.FullName;
                    existing.EmailAddress = c.Email;
                    existing.ContactNumber = c.Phone;
                    existing.Address = c.Address;
                    existing.LoyaltyPoints = c.LoyaltyPoints;
                    existing.IsActive = c.IsActive;
                    existing.SyncStatus = "Synced";
                }
                else
                {
                    db.Customers.Add(new Customer
                    {
                        CustomerCode = "C-" + (c.ClientGeneratedId?.ToString("N")[..8] ?? Guid.NewGuid().ToString("N")[..8]).ToUpperInvariant(),
                        CustomerName = c.FullName,
                        EmailAddress = c.Email,
                        ContactNumber = c.Phone,
                        Address = c.Address,
                        LoyaltyPoints = c.LoyaltyPoints,
                        IsActive = c.IsActive,
                        SyncStatus = "Synced",
                        ClientGeneratedId = c.ClientGeneratedId ?? Guid.NewGuid()
                    });
                }
                syncedCusts++;
            }
        }

        if (batch.Appointments != null)
        {
            var company = await GetTenantCompanyAsync();
            int cutoff = company?.CancellationCutoffHours ?? 24;
            string terms = company?.CancellationPolicyTerms ?? "Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.";

            foreach (var a in batch.Appointments)
            {
                var existing = a.ClientGeneratedId.HasValue
                    ? await db.ServiceAppointments.FirstOrDefaultAsync(x => x.ClientGeneratedId == a.ClientGeneratedId)
                    : null;
                if (existing != null)
                {
                    existing.CustomerId = a.CustomerId;
                    existing.TechnicianId = a.TechnicianId;
                    existing.ServiceType = a.ServiceType;
                    existing.AppointmentDate = a.ScheduledDate;
                    existing.Notes = a.Notes;
                    existing.Status = a.Status;
                    existing.SyncStatus = "Synced";
                }
                else
                {
                    var appt = ToAppointment(a);
                    appt.CancellationCutoffHours = a.CancellationCutoffHours > 0 ? a.CancellationCutoffHours : cutoff;
                    appt.CancellationPolicyTerms = !string.IsNullOrWhiteSpace(a.CancellationPolicyTerms) ? a.CancellationPolicyTerms : terms;
                    appt.CancellationDeadline = a.CancellationDeadline ?? a.ScheduledDate.AddHours(-appt.CancellationCutoffHours);
                    appt.SyncStatus = "Synced";
                    appt.ClientGeneratedId = a.ClientGeneratedId ?? Guid.NewGuid();
                    db.ServiceAppointments.Add(appt);
                }
                syncedAppts++;
            }
        }

        await db.SaveChangesAsync();
        return Ok(new { syncedAppointments = syncedAppts, syncedCustomers = syncedCusts, status = "Success" });
    }

    // =========================================================================
    // Core & Enterprise Manager Endpoints (Feature-Gated)
    // =========================================================================
    [HttpGet("jobs")]
    public async Task<IActionResult> ServiceJobs()
    {
        if (!CheckTierAccess("Standard"))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Service Jobs requires a Standard or Enterprise subscription tier." });
        await using var db = await Db();
        return Ok(await db.ServiceJobs.AsNoTracking().ToListAsync());
    }

    [HttpPost("jobs")]
    public async Task<IActionResult> CreateServiceJob(ServiceJob value)
    {
        if (!CheckTierAccess("Standard"))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Service Jobs requires a Standard or Enterprise subscription tier." });
        await using var db = await Db();

        var appt = await db.ServiceAppointments.FindAsync(value.AppointmentId);
        if (appt == null) return BadRequest(new { error = "AppointmentNotFound", message = $"Appointment #{value.AppointmentId} not found." });

        var tech = await db.Technicians.FindAsync(value.TechnicianId);
        if (tech == null) return BadRequest(new { error = "TechnicianNotFound", message = $"Technician #{value.TechnicianId} not found in active tenant." });

        if (!string.Equals(tech.Status, "Active", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { error = "TechnicianInactive", message = $"Technician '{tech.FullName}' is not active." });

        if (!string.Equals(tech.Specialization?.Trim(), appt.ServiceType?.Trim(), StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { error = "SpecialtyMismatch", message = $"Technician '{tech.FullName}' specializes in '{tech.Specialization}', which does not match job service type '{appt.ServiceType}'." });

        db.ServiceJobs.Add(value);
        await db.SaveChangesAsync();
        return Created($"jobs/{value.ServiceJobId}", value);
    }

    [HttpGet("inventory")]
    public async Task<IActionResult> Inventories()
    {
        if (!CheckTierAccess("Standard"))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Inventory management requires a Standard or Enterprise subscription tier." });
        await using var db = await Db();
        return Ok(await db.Inventories.AsNoTracking().ToListAsync());
    }

    [HttpGet("enterprise/analytics")]
    public async Task<IActionResult> EnterpriseAnalytics()
    {
        if (!CheckTierAccess("Enterprise"))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Analytics Dashboard is an Enterprise-tier exclusive feature." });

        await using var db = await Db();
        return Ok(new
        {
            retentionRate = "94.2%",
            revenueGrowth = "+18.5%",
            technicianUtilization = "88.0%",
            serviceDemandTrends = new[]
            {
                new { service = "Installation", demand = 45 },
                new { service = "Maintenance", demand = 82 },
                new { service = "Repair", demand = 29 }
            }
        });
    }

    // =========================================================================
    // User Profile
    // =========================================================================
    [HttpGet("profile")]
    public async Task<IActionResult> Profile()
    {
        var user = await CurrentUser();
        if (user == null) return NotFound();
        return Ok(new { user.Id, user.UserName, user.Email, tenantName = TenantName, role = User.FindFirstValue(ClaimTypes.Role) });
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(ProfileUpdate value)
    {
        var user = await CurrentUser();
        if (user == null) return NotFound();
        if (!string.IsNullOrWhiteSpace(value.Email) && value.Email != user.Email)
        {
            user.Email = value.Email;
            user.UserName = value.Email;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return BadRequest(result.Errors);
        }
        if (!string.IsNullOrWhiteSpace(value.NewPassword))
        {
            var result = await _userManager.ChangePasswordAsync(user, value.CurrentPassword ?? string.Empty, value.NewPassword);
            if (!result.Succeeded) return BadRequest(result.Errors);
        }
        return await Profile();
    }

    // =========================================================================
    // Helpers
    // =========================================================================
    private async Task<IdentityUser?> CurrentUser()
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return string.IsNullOrWhiteSpace(subject) ? null : await _userManager.FindByIdAsync(subject);
    }

    private static Task<IActionResult> FindResult<T>(T? value) where T : class =>
        Task.FromResult<IActionResult>(value == null ? new NotFoundResult() : new OkObjectResult(value));

    private async Task<IActionResult> Add<T>(T value, string route, Func<T, int> id) where T : class
    {
        await using var db = await Db();
        db.Set<T>().Add(value);
        await db.SaveChangesAsync();
        return Created($"{route}/{id(value)}", value);
    }

    private async Task<IActionResult> Update<T>(int id, T value, Func<TenantCrmDbContext, ValueTask<T?>> find) where T : class
    {
        await using var db = await Db();
        var tracked = await find(db);
        if (tracked == null) return NotFound();

        var entry = db.Entry(tracked);
        var keyProperties = entry.Metadata.FindPrimaryKey()?.Properties
            .Select(property => property.Name)
            .ToHashSet(StringComparer.Ordinal);
        foreach (var property in entry.Properties)
        {
            if (keyProperties?.Contains(property.Metadata.Name) == true)
                continue;

            var sourceProperty = value.GetType().GetProperty(property.Metadata.Name);
            if (sourceProperty == null || !sourceProperty.CanRead)
                continue;

            property.CurrentValue = sourceProperty.GetValue(value);
        }

        await db.SaveChangesAsync();
        return Ok(tracked);
    }

    private async Task<IActionResult> Delete<T>(int id, Func<TenantCrmDbContext, ValueTask<T?>> find) where T : class
    {
        await using var db = await Db();
        var value = await find(db);
        if (value == null) return NotFound();
        db.Remove(value);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static ServiceAppointment ToAppointment(AppointmentDto value) => new()
    {
        CustomerId = value.CustomerId,
        BranchId = value.BranchId,
        TechnicianId = value.TechnicianId,
        AppointmentCode = "A-" + (value.ClientGeneratedId?.ToString("N")[..8] ?? Guid.NewGuid().ToString("N")[..8]).ToUpperInvariant(),
        ServiceType = value.ServiceType,
        AppointmentDate = value.ScheduledDate,
        Notes = value.Notes,
        Status = value.Status,
        AirconBrand = "Carrier",
        AirconModel = "Inverter Split",
        AirconHorsePower = "1.5 HP",
        AirconType = "Split",
        CancellationCutoffHours = value.CancellationCutoffHours > 0 ? value.CancellationCutoffHours : 24,
        CancellationPolicyTerms = value.CancellationPolicyTerms,
        CancellationDeadline = value.CancellationDeadline,
        CancelledAt = value.CancelledAt,
        CancellationReason = value.CancellationReason,
        IsLateCancellation = value.IsLateCancellation,
        ManagerOverrideBy = value.ManagerOverrideBy,
        SyncStatus = value.SyncStatus ?? "Synced",
        ClientGeneratedId = value.ClientGeneratedId
    };
}

public record CustomerDto(
    int CustomerId,
    string FullName,
    string? Email,
    string? Phone,
    string? Address,
    bool IsActive,
    int LoyaltyPoints,
    DateTime CreatedAt,
    string SyncStatus = "Synced",
    Guid? ClientGeneratedId = null);

public record AppointmentDto(
    int AppointmentId,
    int CustomerId,
    int? BranchId,
    int? TechnicianId,
    string ServiceType,
    DateTime ScheduledDate,
    string? Notes,
    string Status,
    int CancellationCutoffHours = 24,
    string? CancellationPolicyTerms = null,
    DateTime? CancellationDeadline = null,
    DateTime? CancelledAt = null,
    string? CancellationReason = null,
    bool IsLateCancellation = false,
    string? ManagerOverrideBy = null,
    string SyncStatus = "Synced",
    Guid? ClientGeneratedId = null);

public record CancelAppointmentDto(string? Reason, bool OverrideLate = false, string? OverrideBy = null);
public record CancellationPolicyDto(int CutoffHours, bool AllowOverride, string? Terms);
public record SyncBatchDto(List<AppointmentDto>? Appointments, List<CustomerDto>? Customers);
public record StatusDto(string Status, string? Reason = null, bool OverrideLate = false);
public record ProfileUpdate(string? Email, string? CurrentPassword, string? NewPassword);
