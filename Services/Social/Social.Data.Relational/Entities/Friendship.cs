using SadeceMotor.Shared.Interfaces;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Entities;

public class Friendship : IEntity
{
    public Guid FriendshipId { get; protected set; }
    public Guid FromAccountId { get; protected set; }
    public string FromFullName { get; protected set; }
    public string FromProfilePicture { get; protected set; }
    public string FromUserName { get; protected set; }
    public Guid ToAccountId { get; protected set; }
    public string ToFullName { get; protected set; }
    public string ToProfilePicture { get; protected set; }
    public string ToUserName { get; protected set; }
    public FriendshipStatus Status { get; protected set; }
    public DateTime CreatedUtc { get; protected set; }

    private Friendship()
    {
    }

    public Friendship(Guid fromAccountId, string fromFullName, string fromProfilePicture, string fromUserName, Guid toAccountId, string toFullName, string toProfilePicture, string toUserName,
        FriendshipStatus status)
    {
        FriendshipId = Guid.NewGuid();
        FromAccountId = fromAccountId;
        FromFullName = fromFullName;
        FromProfilePicture = fromProfilePicture;
        FromUserName = fromUserName;
        ToAccountId = toAccountId;
        ToFullName = toFullName;
        ToProfilePicture = toProfilePicture;
        ToUserName = toUserName;
        Status = status;
        CreatedUtc = DateTime.UtcNow;
    }

    public void ChangeStatus(FriendshipStatus status)
    {
        Status = status;
    }
    
    public void ChangeFromAccountInformation(string fullName, string profilePicture, string userName)
    {
        FromFullName = fullName;
        FromProfilePicture = profilePicture;
        FromUserName = userName;
    }
    
    public void ChangeToAccountInformation(string fullName, string profilePicture, string userName)
    {
        ToFullName = fullName;
        ToProfilePicture = profilePicture;
        ToUserName = userName;
    }
}