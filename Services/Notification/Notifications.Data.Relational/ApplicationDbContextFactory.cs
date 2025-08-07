using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Notifications.Data.Relational;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseNpgsql("Host=18.153.54.171;User Id=identityuser;Password=sadeceidentity;Database=notification-db;")
            .UseSnakeCaseNamingConvention();

        return new ApplicationDbContext(optionsBuilder.Options, null);
    }
}