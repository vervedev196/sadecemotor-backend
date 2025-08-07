namespace Social.API.Features.Communities.PendingJoinRequests;

public class PendingJoinResponse
{
    public Guid AccountId { get; set; }
    public string AccountFullName { get; set; }
    public string ProfilePictureUrl { get; set; }
    public string UserName { get; set; }
}