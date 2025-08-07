using ClassifiedAds.Data.ElasticSearch.Abstractions;
using ClassifiedAds.Data.ElasticSearch.Constants;
using Nest;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

[ElasticsearchType(RelationName = EntityConstants.ClassifiedAd)]
public class ClassifiedAd : BaseEntity<Guid>
{
    [Keyword(Name = "brand_id")] public Guid? BrandId { get; set; }
    [Keyword(Name = "brand_model_id")] public Guid? BrandModelId { get; set; }
    [Keyword(Name = "customer_id")] public Guid CustomerId { get; set; }
    [Keyword(Name = "category_id")] public Guid CategoryId { get; set; }
    [Keyword(Name = "city_id")] public Guid? CityId { get; set; }
    [Keyword(Name = "town_id")] public Guid? TownId { get; set; }

    [Number(NumberType.Integer, Name = "classified_ad_number")]
    public int ClassifiedAdNumber { get; set; }
    
    [Keyword(Name = "slug")] public string? Slug { get; set; }
    [Text(Name = "title")] public string? Title { get; set; }
    [PropertyName("description")] public string? Description { get; set; }

    [Number(NumberType.Double, Name = "price")]
    public decimal Price { get; set; }

    [Keyword(Name = "currency")] public string? Currency { get; set; }

    [Number(NumberType.Integer, Name = "communication_preference")]
    public ElasticCommunicationPreferenceType CommunicationPreference { get; set; }

    [Number(NumberType.Integer, Name = "status")]
    public ElasticClassifiedAdStatusType Status { get; set; }

    [PropertyName("approved_by")] public string? ApprovedBy { get; set; }
    [PropertyName("approved_at")] public DateTime? ApprovedAt { get; set; }

    [Date(Name = "publication_end_date")]
    public DateTime? PublicationEndDate { get; set; }
    
    [Date(Name = "unpublish_date")]
    public DateTime? UnPublishDate { get; set; }

    [Date(Name = "created_utc")]
    public DateTime? CreatedUtc { get; set; }

    [PropertyName("reason")] public string? Reason { get; set; }

    [Nested(Name = "price_history")] public List<ClassifiedAdPriceHistory> ClassifiedAdPriceHistories { get; set; } = new();

    [Object(Name = "brand")] public Brand? Brand { get; set; }
    [Object(Name = "brand_model")] public BrandModel? BrandModel { get; set; }
    [Object(Name = "category")] public Category? Category { get; set; }
    [Object(Name = "city")] public City? City { get; set; }
    [Object(Name = "town")] public Town? Town { get; set; }
    [Nested(Name = "metadata")] public List<Metadata>? Metadata { get; set; }
    [Nested(Name = "featured_metadata")] public List<Metadata>? FeaturedMetadata { get; set; }
    [Nested(Name = "media")] public List<ClassifiedAdMedia>? Media { get; set; }

    [Nested(Name = "accelerate_packages")] public List<ClassifiedAdAcceleratePackage>? AcceleratePackages { get; set; }
    [Object(Name = "extra_fields")] public ExtraFields? ExtraFields { get; set; }
    [Object(Name = "view_counts")] public ViewCounts? ViewCounts { get; set; }
    
    [Text(Name = "commercial_title")] public string? CommercialTitle { get; set; }

    public string GetCoverImageUrl()
    {
        var coverImage = Media.FirstOrDefault(w => w.IsCover);
        if (coverImage != null)
        {
            return coverImage.Url.ToAbsoluteUrl();
        }
        var image = Media.OrderBy(order => order.Order).FirstOrDefault(f => f.Type == ElasticClassifiedAdMediaType.Image);
        return image.Url.ToAbsoluteUrl();
    }
}