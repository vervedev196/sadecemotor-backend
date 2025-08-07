using Nest;
using Social.Data.ElasticSearch.Abstractions;

namespace Social.Data.ElasticSearch.Entities;

public class Event : BaseEntity<Guid>
{
    [Keyword(Name = "owner_id")] public Guid OwnerId { get; set; }
    [PropertyName("name")] public string Title { get; set; }
    [PropertyName("description")] public string? Description { get; set; }

    [Number(NumberType.Integer, Name = "type")]
    public ElasticEventType Type { get; set; }

    [PropertyName("image_url")] public string? ImageUrl { get; set; }
    [PropertyName("cropped_image_url")] public string? CroppedImageUrl { get; set; }
    [PropertyName("location")] public string? Location { get; set; }
    [PropertyName("latitude")] public string? Latitude { get; set; }
    [PropertyName("longitude")] public string? Longitude { get; set; }
    [Date(Name = "start_date")] public DateTime? StartDate { get; set; }
    [Date(Name = "end_date")] public DateTime? EndDate { get; set; }
    [Nested(Name = "accounts")] public List<AccountEvent>? AccountEvents { get; set; }
    [Nested(Name = "posts")] public List<EventPost>? EventPosts { get; set; }
    [Number(NumberType.Integer, Name = "total_posts")] public int TotalPosts { get; set; }
    [Number(NumberType.Integer, Name = "total_accounts")] public int TotalAccounts { get; set; }
    [PropertyName("created_by")] public string? CreatedBy { get; set; }
    [Date(Name = "created_at")] public DateTime CreatedAt { get; set; }
}