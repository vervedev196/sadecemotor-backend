namespace Marketplace.API.Features.OpportunityCategories.Highlights
{
    public class GetHighlightsOpportunityCategoriesResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? ImageUrl { get; set; }
        public string? MobileImageUrl { get; set; }
        public string? IconUrl { get; set; }
        public bool IsComingSoon { get; set; }
        public string Slug { get; set; }
        
        public string? Type { get; set; }
        public Guid? ParentId { get; set; }
    }
}
