using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Data.Relational.Entities;

public class ClassifiedAdAcceleratePackage : Entity
{
    public Guid ClassifiedAdAcceleratePackageId { get; protected set; }
    public Guid ClassifiedAdId { get; protected set; }
    public Guid AcceleratePackagePriceId { get; protected set; }
    public Guid PaymentId { get; protected set; }
    public Money Price { get; protected set; }
    public AcceleratePlace AcceleratePlace { get; protected set; }
    public DateTime StartDate { get; protected set; }
    public DateTime EndDate { get; protected set; }
    public ClassifiedAdAcceleratePackagePeriod Period { get; protected set; }
    public ClassifiedAdAcceleratePackageStatus Status { get; set; }

    public virtual ClassifiedAd ClassifiedAd { get; protected set; }
    public virtual AcceleratePackagePrice AcceleratePackagePrice { get; protected set; }

    private ClassifiedAdAcceleratePackage()
    {
    }

    public ClassifiedAdAcceleratePackage(Guid classifiedAdId, Guid acceleratePackagePriceId, AcceleratePlace acceleratePlace,
        ClassifiedAdAcceleratePackagePeriod period, Money price, string createdBy)
    {
        ClassifiedAdAcceleratePackageId = Guid.NewGuid();
        ClassifiedAdId = classifiedAdId;
        AcceleratePackagePriceId = acceleratePackagePriceId;
        AcceleratePlace = acceleratePlace;
        StartDate = DateTime.UtcNow;
        EndDate = period == ClassifiedAdAcceleratePackagePeriod.Weekly
            ? StartDate.AddDays(7)
            : StartDate.AddDays(30);
        Period = period;
        Status = ClassifiedAdAcceleratePackageStatus.PendingPayment;
        Price = price;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void UpdatePeriodAndPrice(ClassifiedAdAcceleratePackagePeriod period, Money price, string modifiedBy)
    {
        Period = period;
        Price = price;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeStatus(ClassifiedAdAcceleratePackageStatus status, string modifiedBy)
    {
        Status = status;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void SetPaymentId(Guid paymentId)
    {
        PaymentId = paymentId;
    }
    
    public void SetStartAndEndDate(DateTime startDate, DateTime endDate, string modifiedBy)
    {
        StartDate = startDate;
        EndDate = endDate;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public ClassifiedAdAcceleratePackage(ClassifiedAdAcceleratePackageStatus status, Guid classifiedAdId, Guid acceleratePackagePriceId, AcceleratePlace acceleratePlace, ClassifiedAdAcceleratePackagePeriod period, Money price, string createdBy)
        : this(classifiedAdId, acceleratePackagePriceId, acceleratePlace, period, price, createdBy)
    {
        Status = status;
    }
    
    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}