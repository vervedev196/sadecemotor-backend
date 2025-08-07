namespace Social.API.Features.Events.CreatePost;

public class CreateEventPostResponse
{
    public Guid Id { get; set; }
    public string Content { get; set; }
    public List<string>? Medias { get; set; }
}