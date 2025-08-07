using ClassifiedAds.Data.Relational.ValueObjects;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class AcceleratePackagePrice : Entity
{
    public Guid AcceleratePackagePriceId { get; protected set; }
    public Guid AcceleratePackageId { get; protected set; }
    public Guid CategoryId { get; protected set; }
    public Money MonthPrice { get; protected set; }
    public Money WeekPrice { get; protected set; }

    public virtual AcceleratePackage AcceleratePackage { get; protected set; }

    private AcceleratePackagePrice()
    {
    }

    public AcceleratePackagePrice(Guid acceleratePackageId, Guid categoryId, Money monthlyPrice, Money weeklyPrice)
    {
        AcceleratePackagePriceId = Guid.NewGuid();
        AcceleratePackageId = acceleratePackageId;
        CategoryId = categoryId;
        MonthPrice = monthlyPrice;
        WeekPrice = weeklyPrice;
    }

    public AcceleratePackagePrice(Guid acceleratePackagePriceId, Guid acceleratePackageId, Guid categoryId, Money monthlyPrice, 
        Money weeklyPrice) : this(acceleratePackageId, categoryId, monthlyPrice, weeklyPrice)
    {
        AcceleratePackagePriceId = acceleratePackagePriceId;
    }
    
    public AcceleratePackagePrice(Guid acceleratePackagePriceId, Guid acceleratePackageId, Guid categoryId)
    {
        AcceleratePackagePriceId = Guid.NewGuid();
        AcceleratePackageId = acceleratePackageId;
        CategoryId = categoryId;
    }

    public void Update(Money monthlyPrice, Money weeklyPrice, string modifiedBy)
    {
        MonthPrice = monthlyPrice;
        WeekPrice = weeklyPrice;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}