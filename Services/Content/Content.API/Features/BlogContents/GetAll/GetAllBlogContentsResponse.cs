namespace Content.API.Features.BlogContents.GetAll;

public class GetAllBlogContentsResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string ThumbnailImageUrl { get; set; }
    public string Slug { get; set; }
    public int ReadingTime { get; set; }
    public int ViewCount { get; set; }
    public DateTime PublishedDate { get; set; }
    public GetAllBlogContentsAuthor Author { get; set; }
    public GetAllBlogContentsCategory Category { get; set; }
}

public class GetAllBlogContentsAuthor
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string ImageUrl { get; set; }
}

public class GetAllBlogContentsCategory
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
}