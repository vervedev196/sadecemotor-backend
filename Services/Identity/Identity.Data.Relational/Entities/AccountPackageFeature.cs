using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Entities;

public class AccountPackageFeature : IEntity
{
    public Guid AccountPackageFeatureId { get; set; }
    public Guid AccountPackageId { get; set; }
    public string Name { get; set; }
    public PackageFeatureType PackageFeatureType { get; set; }
    public string? PackageFeatureTypeKey { get; set; } //like acceleratetype enum
    public int PackageFeatureTypeQuota { get; set; }
    
    public virtual AccountPackage AccountPackage { get; protected set; }
    public virtual ICollection<AccountPackageFeatureUsage> AccountPackageFeatureUsages { get; protected set; }

    private AccountPackageFeature() {}
    
    public AccountPackageFeature(string name, PackageFeatureType packageFeatureType, string? packageFeatureTypeKey, int packageFeatureTypeQuota)
    {
        AccountPackageFeatureId = Guid.NewGuid();
        Name = name;
        PackageFeatureType = packageFeatureType;
        PackageFeatureTypeKey = packageFeatureTypeKey;
        PackageFeatureTypeQuota = packageFeatureTypeQuota;
    }
    
    public void Update(string name, PackageFeatureType packageFeatureType, string? packageFeatureTypeKey, int packageFeatureTypeQuota)
    {
        Name = name;
        PackageFeatureType = packageFeatureType;
        PackageFeatureTypeKey = packageFeatureTypeKey;
        PackageFeatureTypeQuota = packageFeatureTypeQuota;
    }
}