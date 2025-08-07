namespace Social.API.Features.Friendships.GetProfileById;

public class GetProfileByIdResponse
{
    public Guid AccountId { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string ProfilePhotoUrl { get; set; }
    public string CoverPhotoUrl { get; set; }
    public string Phone { get; set; }
    public bool HasRelation { get; set; }
    public bool Requested { get; set; }
    public bool IsAcceptable { get; set; }
    public DateTime CreatedAt { get; set; }
}