using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ClassifiedAds.Data.Relational;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseNpgsql("Host=18.153.54.171;User Id=identityuser;Password=sadeceidentity;Database=classified-ad-db;Include Error Detail=true;");
        //optionsBuilder.UseNpgsql("Host=sadecemotor-preprod-aurora-postgre.cr2i8u446093.eu-central-1.rds.amazonaws.com;User Id=postgres;Password=Xm0rQmnb!^0ULu^s;Database=pre-prod-classified-ad-db;Pooling=true;Minimum Pool Size=0;Maximum Pool Size=5000;");
        return new ApplicationDbContext(optionsBuilder.Options);
    }
}