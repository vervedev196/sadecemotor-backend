namespace Social.API.Features.Posts.HasNewPosts;

public class HasNewPostsResponse(DateTime? from, int count)
{
    public DateTime? From { get; } = from;
    public int Count { get; } = count;
}