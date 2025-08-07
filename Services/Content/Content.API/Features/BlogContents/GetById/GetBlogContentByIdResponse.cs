using Content.API.Enums;

namespace Content.API.Features.BlogContents.GetById;

public class GetBlogContentByIdResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Body { get; set; }
    public string CoverImageUrl { get; set; }
    public string ThumbnailImageUrl { get; set; }
    public string Slug { get; set; }
    public int ReadingTime { get; set; }
    public DateTime PublishedDate { get; set; }
    public GetBlogContentByIdAuthor Author { get; set; }
    public GetBlogContentByIdCategory Category { get; set; }
    public bool IsContentOfDay { get; set; }
    public bool IsHighlight { get; set; }
    public bool IsMainPageShow { get; set; }

    public BlogContentStatusType ContentStatus { get; set; }
}

public class GetBlogContentByIdAuthor
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string ImageUrl { get; set; }
}

public class GetBlogContentByIdCategory
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}