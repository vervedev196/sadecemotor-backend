using Marketplace.Data.Relational.Enums;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetById
{
    public class GetOpportunityCategoryCampaignByIdResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Slug { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string? CompanyImageUrl { get; set; }
        public string? CompanyIconUrl { get; set; }
        public string? ImageUrl { get; set; }
        public string? Url { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public StatusType? StatusType { get; set; }
        public bool ShowOnHomepage { get; set; }
        public int? Order { get; set; }
    }
}
