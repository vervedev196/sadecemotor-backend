using Identity.Data.Relational.ValueObjects;
using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Entities;

public class AccountPackage : Entity
{
    public Guid AccountPackageId { get; protected set; }
    public Guid? ReferenceAccountPackageId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public Guid PackageId { get; protected set; }
    public PackagePeriod PackagePeriod { get; protected set; }
    public DateTime? StartDate { get; protected set; }
    public DateTime? EndDate { get; protected set; }
    public Money Price { get; protected set; }
    public bool IsSubscription { get; protected set; }
    public AccountPackageStatus Status { get; protected set; }
    public Guid PaymentId { get; protected set; }
    
    public virtual List<AccountPackageFeature> AccountPackageFeatures { get; protected set; }
    public virtual Package Package { get; protected set; }
    
    private AccountPackage(){}

    public AccountPackage(Guid accountId, Guid packageId, PackagePeriod packagePeriod, Money price, string createdBy)
    {
        AccountPackageId = Guid.NewGuid();
        AccountId = accountId;
        PackageId = packageId;
        PackagePeriod = packagePeriod;
        Price = price;
        Status = AccountPackageStatus.PendingPayment;
        
        CreatedUtc = DateTime.UtcNow;
        CreatedBy = createdBy;
    }

    public void SetDates(DateTime startDate,
        DateTime endDate)
    {
        StartDate = startDate;
        EndDate = endDate;
    }

    public void SetPayment(Guid paymentId)
    {
        Status = AccountPackageStatus.Active;
        PaymentId = paymentId;
    }
    
    public void SetStatus(AccountPackageStatus status)
    {
        Status = status;
    }

    public void SetAsPaymentFree()
    {
        Status = AccountPackageStatus.Active;
    }
    
    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
    
    public void SetPackageFeatures(List<AccountPackageFeature> accountPackageFeatures)
    {
        AccountPackageFeatures = accountPackageFeatures;
    }
}