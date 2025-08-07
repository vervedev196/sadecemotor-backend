using Social.Data.Relational.Enums;

namespace Social.API.Features.Posts.GetComplainedPosts;

public class GetComplainedPostsResponse
{
    public Guid Id { get; set; }
    public string Reason { get; set; }
    public DateTime ComplaintDate { get; set; }
    public Guid AccountId { get; set; }
    public string UserName { get; set; }
    public ComplainStatusType Status { get; set; }

    public GetComplainedCommunitiesResponsePost Post { get; set; }
}

public class GetComplainedCommunitiesResponsePost
{
    public Guid Id { get; set; }
    public string Content { get; set; }
    public DateTime PostDate { get; set; }
    public PostShareType ShareType { get; set; }
    public PostFilterType PostType { get; set; }
    public Guid AccountId { get; set; }
    public string UserName { get; set; }
}