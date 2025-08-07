using Identity.Data.Relational.ValueObjects;
using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Entities;

public class Package : Entity
{
    public Guid PackageId { get; protected set; }
    public PackageType PackageType { get; protected set; }
    public string Name { get; protected set; }
    public List<PackagePeriodPrice> PackagePeriodPrices { get; protected set; }
    public List<string> FeatureDescriptions { get; protected set; }
    public bool IsVisible { get; protected set; }
    public bool IsDefaultForAll { get; protected set; }
    public int Order { get; protected set; }
    public bool IsSubscription { get; protected set; }

    public virtual ICollection<PackageFeature> PackageFeatures { get; protected set; }

    
    private Package()
    {
    }

    public Package(PackageType packageType, string name, List<PackagePeriodPrice> packagePeriodPrices, List<string> featureDescriptions, bool isVisible, bool isDefaultForAll, bool isSubscription, int order)
    {
        PackageId = Guid.NewGuid();
        PackageType = packageType;
        Name = name;
        PackagePeriodPrices = packagePeriodPrices;
        FeatureDescriptions = featureDescriptions;
        IsVisible = isVisible;
        IsDefaultForAll = isDefaultForAll;
        IsSubscription = isSubscription;
        Order = order;
    }
}

public class PackagePeriodPrice
{
    public Money Price { get; set; }
    public PackagePeriod Period { get; set; }
}