namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetAllBySlug
{
    public class GetAllOpportunityCategoryCampaignsBySlugResponse
    {
        public string Title { get; set; }
        public string? Slug { get; set; }
        public string CategoryName { get; set; }
        public string CompanyName { get; set; }
        public string? CompanyImageUrl { get; set; }
        public string? ImageUrl { get; set; }
        public string? IconUrl { get; set; }
        public string? Url { get; set; }
    }
}
