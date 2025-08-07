using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Entities;

public class PackageFeature : Entity
{
    private PackageFeature()
    {
    }

    public PackageFeature(string name, bool isMainFeature, PackageFeatureType packageFeatureType,
        string? packageFeatureTypeKey, int packageFeatureTypeQuota)
    {
        PackageFeatureId = Guid.NewGuid();
        Name = name;
        IsMainFeature = isMainFeature;
        PackageFeatureType = packageFeatureType;
        PackageFeatureTypeKey = packageFeatureTypeKey;
        PackageFeatureTypeQuota = packageFeatureTypeQuota;
    }

    public Guid PackageFeatureId { get; set; }
    public string Name { get; set; }
    public bool IsMainFeature { get; set; }
    public PackageFeatureType PackageFeatureType { get; set; }
    public string? PackageFeatureTypeKey { get; set; } //like acceleratetype enum
    public int PackageFeatureTypeQuota { get; set; }

    public void Update(string name, bool isMainFeature, PackageFeatureType packageFeatureType,
        string? packageFeatureTypeKey, int packageFeatureTypeQuota)
    {
        Name = name;
        IsMainFeature = isMainFeature;
        PackageFeatureType = packageFeatureType;
        PackageFeatureTypeKey = packageFeatureTypeKey;
        PackageFeatureTypeQuota = packageFeatureTypeQuota;
    }
}