using Identity.Data.ElasticSearch.Abstractions;
using Nest;

namespace Identity.Data.ElasticSearch.Entities;

public class AccountPackage : BaseEntity<Guid>
{
    [Keyword(Name = "account_id")] public Guid AccountId { get; set; }
    [Keyword(Name = "package_id")] public Guid PackageId { get; set; }
    [Keyword(Name = "package_name")] public string PackageName { get; set; }

    [Number(NumberType.Integer, Name = "status")]
    public ElasticAccountPackageStatusType Status { get; set; }

    [Number(NumberType.Integer, Name = "package_type")]
    public ElasticAccountPackageType PackageType { get; set; }
}

public enum ElasticAccountPackageType
{
    ClassifiedAdBasic,
    ClassifiedAdCorporate
}