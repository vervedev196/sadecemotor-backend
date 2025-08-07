using ClassifiedAds.Data.ElasticSearch.Entities;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetBySearchAndFilter;

public class GetClassifiedAdsBySearchAndFilterResponse
{
    public Guid Id { get; set; }
    public int ClassifiedAdNumber { get; set; }
    public string Title { get; set; }
    public string ImageUrl { get; set; }
    public Guid AccountId { get; set; }
    public DateTime? PublicationEndDate { get; set; }
    public int RemainingDay { get; set; }
    public DateTime ApprovalDate { get; set; }
    public DateTime CreateDate { get; set; }
    public string CategoryName { get; set; }
    public string BrandName { get; set; }
    public bool PaymentStatus { get; set; }
    public string CityName { get; set; }
    public string TownName { get; set; }
    public ElasticClassifiedAdStatusType Status { get; set; }
    public GetClassifiedAdsBySearchAndFilterResponseAccount Account { get; set; }
    public List<GetClassifiedAdsBySearchAndFilterResponseAcceleratePackage> AcceleratePakcages { get; set; }
}

public class GetClassifiedAdsBySearchAndFilterResponseAcceleratePackage
{
    public Guid Id { get; set; }
    public ElasticAcceleratePlace AcceleratePlace { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ElasticAcceleratePackageStatus Status { get; set; }
}

public class GetClassifiedAdsBySearchAndFilterResponseAccount
{
    public Guid AccountId { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}