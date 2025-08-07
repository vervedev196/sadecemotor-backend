using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Data.Relational.Entities;

public class AcceleratePackage : Entity
{
    public Guid AcceleratePackageId { get; protected set; }
    public string Name { get; protected set; }
    public string Description { get; protected set; }
    public List<string> Features { get; protected set; }
    public AcceleratePlace AcceleratePlace { get; protected set; }
    public bool IsPopular { get; set; }
    public bool Required { get; set; }
    public int Order { get; set; }
    
    public virtual List<AcceleratePackagePrice> AcceleratePrices { get; protected set; }

    private AcceleratePackage()
    {
    }

    public AcceleratePackage(string name, string description, List<string> features, AcceleratePlace place, bool isPopular, string createdBy)
    {
        AcceleratePackageId = Guid.NewGuid();
        Name = name;
        Description = description;
        Features = features;
        AcceleratePlace = place;
        IsPopular = isPopular;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public AcceleratePackage(Guid acceleratePackageId, string name, string description, List<string> features, AcceleratePlace place,
        bool isPopular, string createdBy) : this (name, description, features, place, isPopular, createdBy)
    {
        AcceleratePackageId = acceleratePackageId;
    }

    public void Update(string name, string description, List<string> features, bool isPopular, string modifiedBy)
    {
        Name = name;
        Description = description;
        Features = features;
        IsPopular = isPopular;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}