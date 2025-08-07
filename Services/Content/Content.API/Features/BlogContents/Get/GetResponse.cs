using Content.API.Data.ValueObjects;
using Content.API.Enums;

namespace Content.API.Features.BlogContents.Get;

public class GetContentResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Body { get; set; }
    public string CoverImageUrl { get; set; }
    public string Slug { get; set; }
    public int ReadingTime { get; set; }
    public DateTime PublishedDate { get; set; }
    public ContentReaction Reaction { get; set; }
    public ContentReactionType? SelectedReactionType { get; set; }
    public GetContentAuthor Author { get; set; }
    public GetContentCategory Category { get; set; }
}

public class GetContentAuthor
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string ImageUrl { get; set; }
}

public class GetContentCategory
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
}