using System.Reflection;
using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;

namespace ClassifiedAds.Data.Relational;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> dbContextOptions) : DbContext(dbContextOptions)
{
    public DbSet<AcceleratePackage> AcceleratePackages { get; set; }
    public DbSet<AcceleratePackagePrice> AcceleratePackagePrices { get; set; }

    public DbSet<Brand> Brands { get; set; }
    public DbSet<BrandModel> BrandModels { get; set; }
    public DbSet<BrandPool> BrandPools { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<ClassifiedAdAcceleratePackage> ClassifiedAdAcceleratePackages { get; set; }
    public DbSet<ClassifiedAd> ClassifiedAds { get; set; }
    public DbSet<ClassifiedAdMedia> ClassifiedAdMedia { get; set; }
    public DbSet<ClassifiedAdEditMedia> ClassifiedAdEditMedias { get; set; }

    public DbSet<FavoriteClassifiedAd> FavoriteClassifiedAds { get; set; }
    public DbSet<FavoriteClassifiedAdList> FavoriteClassifiedAdLists { get; set; }

    public DbSet<Metadata> Metadata { get; set; }
    public DbSet<MetadataForm> MetadataForms { get; set; }
    public DbSet<MetadataType> MetadataTypes { get; set; }
    public DbSet<MetadataTypeGroup> MetadataTypeGroups { get; set; }
    public DbSet<MetadataValue> MetadataValues { get; set; }
    public DbSet<Motorcycle> Motorcycles { get; set; }
    public DbSet<MotorcycleComparison> MotorcycleComparisons { get; set; }
    public DbSet<MotorcycleComparisonRating> MotorcycleComparisonRatings { get; set; }
    public DbSet<MotorcycleMetadataTypeValue> MotorcycleMetadataTypeValues { get; set; }
    
    public DbSet<Town> Towns { get; set; }
    public DbSet<VehicleType> VehicleTypes { get; set; }
    public DbSet<ClassifiedAdComplaint> ClassifiedAdComplaints { get; set; }

    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<ConversationComplain> ConversationComplains { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<DataImport> DataImports { get; set; }
    
    public DbSet<Menu> Menus { get; set; }
    public DbSet<MenuItem> MenuItems { get; set; }
    
    
    public DbSet<ClassifiedAdSearch> ClassifiedAdSearchs { get; set; }

    public double DatePart(string datePartArg, DateTime? date) => throw new InvalidOperationException($"{nameof(DatePart)} cannot be called client side.");

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasSequence<int>("ClassifiedAdNumbers").StartsAt(1000000000).IncrementsBy(1);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        var datePartMethodInfo = typeof(ApplicationDbContext).GetRuntimeMethod(nameof(DatePart), new[] { typeof(string), typeof(DateTime) });
        if (datePartMethodInfo != null)
            builder.HasDbFunction(datePartMethodInfo)
                .HasTranslation(args =>
                    new SqlFunctionExpression("date_part",
                        new[]
                        {
                            new SqlFragmentExpression("'" + (args.ToArray()[0] as SqlConstantExpression)?.Value?.ToString() + "'"),
                            args.ToArray()[1]
                        },
                        false,
                        new[] { false, false },
                        typeof(double),
                        RelationalTypeMapping.NullMapping
                    )
                );
    }
}