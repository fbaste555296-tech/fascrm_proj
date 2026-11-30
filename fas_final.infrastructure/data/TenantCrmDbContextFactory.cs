using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace fas_final.infrastructure.data;

public sealed class TenantCrmDbContextFactory
    : IDesignTimeDbContextFactory<TenantCrmDbContext>
{
    public TenantCrmDbContext CreateDbContext(string[] args)
    {
        var configPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "fas_final.API");
        var configuration = new ConfigurationBuilder().SetBasePath(configPath).AddJsonFile("appsettings.json", optional: false).AddJsonFile("appsettings.Development.json", optional: true).Build();
        var connectionString = configuration.GetConnectionString("TenantA") ?? throw new InvalidOperationException("TenantA connection string is missing.");

        var optionsBuilder = new DbContextOptionsBuilder<TenantCrmDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new TenantCrmDbContext(optionsBuilder.Options);
    }
}
