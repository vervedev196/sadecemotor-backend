namespace Content.API.Features.BlogContents.GetContentOfDay;

public class GetContentOfDayResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string ThumbnailImageUrl { get; set; }
    public string Slug { get; set; }
    public int ReadingTime { get; set; }
    public DateTime PublishedDate { get; set; }
    
    public GetContentOfDayAuthor Author { get; set; }
    public GetContentOfDayCategory Category { get; set; }
    
}

public class GetContentOfDayAuthor
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string ImageUrl { get; set; }
}

public class GetContentOfDayCategory
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
}