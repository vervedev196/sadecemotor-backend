using Content.API.Enums;

namespace Content.API.Features.BlogContents.Search;

public class SearchBlogContentResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public SearchBlogContentResponseBlogCategory BlogCategory { get; set; }
    public DateTime PublicationDate { get; set; }
    public SearchBlogContentResponseAuthor Author { get; set; }
    public BlogContentStatusType Status { get; set; }
}

public class SearchBlogContentResponseAuthor
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}

public class SearchBlogContentResponseBlogCategory
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}