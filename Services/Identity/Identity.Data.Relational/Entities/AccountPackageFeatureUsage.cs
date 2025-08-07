using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Entities;

public class AccountPackageFeatureUsage : Entity
{
    private AccountPackageFeatureUsage()
    {
    }

    public AccountPackageFeatureUsage(Guid accountPackageFeatureId, int usedAmount)
    {
        AccountPackageFeatureUsageId = Guid.NewGuid();
        AccountPackageFeatureId = accountPackageFeatureId;
        UsedAmount = usedAmount;
    }

    public Guid AccountPackageFeatureUsageId { get; protected set; }
    public Guid AccountPackageFeatureId { get; protected set; }
    public int UsedAmount { get; protected set; }

    public virtual AccountPackageFeature AccountPackageFeature { get; protected set; }
}