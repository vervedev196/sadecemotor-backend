using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Payments.Data.Relational;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseNpgsql("Host=sadecemotor-preprod-aurora-postgre.cr2i8u446093.eu-central-1.rds.amazonaws.com;User Id=postgres;Password=Xm0rQmnb!^0ULu^s;Database=pre-prod-payments-db;");

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}