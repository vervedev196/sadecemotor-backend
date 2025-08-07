using Identity.Data.ElasticSearch.Abstractions;
using Nest;

namespace Identity.Data.ElasticSearch.Entities;

public class AccountClassifiedAdAcceleratePackage : BaseEntity<Guid>
{
    [Keyword(Name = "accelerate_package_id")]
    public Guid AcceleratePackageId { get; set; }

    [Keyword(Name = "classified_ad_id")] public Guid ClassifiedAdId { get; set; }
    [PropertyName("period")] public string AcceleratePackagePeriod { get; set; }

    [Number(NumberType.Integer, Name = "accelerate_place")]
    public ElasticAcceleratePlace AcceleratePlace { get; set; }

    [Number(NumberType.Integer, Name = "status")]
    public ElasticAcceleratePackageStatus Status { get; set; }
    [Date(Name = "end_date")] public DateTime EndDate { get; set; }
    [PropertyName("name")] public string AcceleratePackageName { get; set; }
}

public enum ElasticAcceleratePlace
{
    ShowInExplore,
    Showcase,
    ShowInCategoryPage,
    ShowAtTop,
    MakeDifferent,
    ExtraClassifiedAdQuota
}

public enum ElasticAcceleratePackageStatus
{
    PendingPayment,
    Active,
    Ended
}