using Nest;
using Social.Data.ElasticSearch.Abstractions;

namespace Social.Data.ElasticSearch.Entities;

[ElasticsearchType(RelationName = "community")]
public class Community : BaseEntity<Guid>
{
    [PropertyName("name")] public string Name { get; set; }
    [PropertyName("owner_id")] public Guid OwnerId { get; set; }
    [Keyword(Name = "created_by")] public string? CreatedBy { get; set; }
    [Date(Name = "created_at")] public DateTime CreatedAt { get; set; }
    [Keyword(Name = "logo_url")] public string? LogoUrl { get; set; }
    [Keyword(Name = "cover_image_url")] public string? CoverImageUrl { get; set; }
    [PropertyName("description")] public string? Description { get; set; }
    [PropertyName("close_reason")] public string? CloseReason { get; set; }
    [Object(Name = "image_position")] public ElasticImagePosition? ImagePosition { get; set; }

    [Number(NumberType.Integer, Name = "privacy_type")]
    public ElasticCommunityPrivacyType PrivacyType { get; set; }

    [Nested(Name = "accounts")] public List<ElasticAccountCommunity>? AccountCommunity { get; set; }
    [Number(Name = "members_count")] public int MembersCount { get; set; }
}