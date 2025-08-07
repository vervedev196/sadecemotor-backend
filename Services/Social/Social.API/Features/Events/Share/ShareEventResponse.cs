namespace Social.API.Features.Events.Share;

public class ShareEventResponse
{
    public Guid PostId { get; set; }
    public string? Message { get; set; }
    public List<Guid>? Communities { get; set; }
}