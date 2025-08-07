using Nest;
using Social.Data.ElasticSearch.Abstractions;

namespace Social.Data.ElasticSearch.Entities;

public class CommentLike : BaseEntity<Guid>
{
    [Keyword(Name = "account_id")] public Guid AccountId { get; set; }
    [Date(Name = "like_date")] public DateTime LikeDate { get; set; }
}