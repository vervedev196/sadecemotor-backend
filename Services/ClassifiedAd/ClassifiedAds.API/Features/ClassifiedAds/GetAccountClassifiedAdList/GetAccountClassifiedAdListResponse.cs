using ClassifiedAds.API.Features.ClassifiedAds.GetBySearchAndFilter;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAdList;

public class GetAccountClassifiedAdListResponse
{
    public Guid Id { get; set; }
    public int ClassifiedAdNumber { get; set; }
    public string CategoryName { get; set; }
    public string BrandName { get; set; }
    public DateTime? PublicationDate { get; set; }
    public DateTime? UnPublishDate { get; set; }
    public DateTime CreationDate { get; set; }
    public string Title { get; set; }
    public string CityName { get; set; }
    public string TownName { get; set; }
    public bool PaymentStatus { get; set; }
    public int? RemainingDayCount { get; set; }
    public ClassifiedAdStatusType Status { get; set; }
    public string ImageUrl { get; set; }
    public List<GetAccountClassifiedAdListResponseAcceleratePackage> AcceleratePakcages { get; set; }
}

public class GetAccountClassifiedAdListResponseAcceleratePackage
{
    public Guid Id { get; set; }
    public ElasticAcceleratePlace AcceleratePlace { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ElasticAcceleratePackageStatus Status { get; set; }
}