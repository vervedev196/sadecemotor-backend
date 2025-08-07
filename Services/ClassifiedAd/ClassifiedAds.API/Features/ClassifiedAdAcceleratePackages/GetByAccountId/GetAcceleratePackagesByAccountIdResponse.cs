using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.ValueObjects;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.GetByAccountId;

public class GetAcceleratePackagesByAccountIdResponse
{
    public Guid Id { get; set; }
    public Guid AcceleratePackageId { get; set; }
    public Guid ClassifiedAdId { get; set; }
    public Guid PaymentId { get; set; }
    public string PackageName { get; set; }
    public AcceleratePlace AcceleratePlace { get; set; }
    public ClassifiedAdAcceleratePackagePeriod Period { get; set; }
    public DateTime CreatedAt { get; set; }
    public ClassifiedAdAcceleratePackageStatus PackageStatus { get; set; }
    public Money Price { get; set; }
    
}