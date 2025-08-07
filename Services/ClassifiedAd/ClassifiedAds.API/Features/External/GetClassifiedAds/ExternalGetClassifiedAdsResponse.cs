using ClassifiedAds.Data.ElasticSearch.Entities;

namespace ClassifiedAds.API.Features.External.GetClassifiedAds
{
    public class ExternalGetClassifiedAdsResponse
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
        public string CityName { get; set; }
        public string TownName { get; set; }
        public ElasticClassifiedAdStatusType Status { get; set; }
        public ExternalGetClassifiedAdsResponseAccount Account { get; set; }
    }

    public class ExternalGetClassifiedAdsResponseAccount
    {
        public Guid AccountId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
