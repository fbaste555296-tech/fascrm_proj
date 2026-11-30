using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace fas_final.infrastructure.data;

public sealed class MasterCrmDbContextFactory : IDesignTimeDbContextFactory<MasterCrmDbContext>
{
    public MasterCrmDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MasterCrmDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=db80283.public.databaseasp.net; Database=db80283; User Id=db80283; Password=fascrm123; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True;",
            sqlServer => sqlServer.MigrationsAssembly(typeof(MasterCrmDbContext).Assembly.GetName().Name));

        return new MasterCrmDbContext(optionsBuilder.Options);
    }
}