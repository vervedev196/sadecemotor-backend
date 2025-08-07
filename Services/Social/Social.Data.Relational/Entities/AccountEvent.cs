using SadeceMotor.Shared.Interfaces;

namespace Social.Data.Relational.Entities;

public class AccountEvent : IEntity, ISoftDelete
{
    public Guid AccountEventId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public Guid EventId { get; protected set; }
    public string AccountFullName { get; protected set; }
    public string? UserName { get; protected set; }
    public string? ProfilePictureUrl { get; protected set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedUtc { get; set; }

    public virtual Event Event { get; protected set; }

    private AccountEvent()
    {
    }

    public AccountEvent(Guid accountId, Guid eventId, string accountFullName, string? username, string? profilePictureUrl)
    {
        AccountEventId = Guid.NewGuid();
        AccountId = accountId;
        EventId = eventId;
        AccountFullName = accountFullName;
        UserName = username;
        ProfilePictureUrl = profilePictureUrl;
    }
    
    public void ChangeAccountInformation(string accountFullName, string profilePictureUrl, string? username)
    {
        AccountFullName = accountFullName;
        ProfilePictureUrl = profilePictureUrl;
        UserName = username;
    }
}