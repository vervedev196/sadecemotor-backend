using SadeceMotor.Shared.Interfaces;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Entities;

public class AccountCommunity : IEntity, ISoftDelete
{
    public Guid AccountCommunityId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public Guid CommunityId { get; protected set; }
    public string AccountFullName { get; protected set; }
    public string? UserName { get; protected set; }
    public string? ProfilePictureUrl { get; protected set; }
    public CommunityAcceptanceType AcceptanceStatus { get; protected set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedUtc { get; set; }

    public virtual Community Community { get; protected set; }

    private AccountCommunity()
    {
    }

    public AccountCommunity(Guid accountId, Guid communityId, string accountFullName, string? username, string? profilePictureUrl)
    {
        AccountCommunityId = Guid.NewGuid();
        AccountId = accountId;
        CommunityId = communityId;
        AccountFullName = accountFullName;
        UserName = username;
        ProfilePictureUrl = profilePictureUrl;
        AcceptanceStatus = CommunityAcceptanceType.Pending;
    }

    public void ResetAcceptanceStatus()
    {
        AcceptanceStatus = CommunityAcceptanceType.Pending;
    }

    public void Accept()
    {
        AcceptanceStatus = CommunityAcceptanceType.Accepted;
    }

    public void Reject()
    {
        AcceptanceStatus = CommunityAcceptanceType.Rejected;
    }

    public void Update(string fullname, string? username, string? profilePictureUrl, CommunityAcceptanceType status)
    {
        AccountFullName = fullname;
        UserName = username;
        ProfilePictureUrl = profilePictureUrl;
        AcceptanceStatus = status;
    }

    public void ChangeAccountInformation(string fullname, string? profilePictureUrl, string? username)
    {
        AccountFullName = fullname;
        UserName = username;
        ProfilePictureUrl = profilePictureUrl;
    }
}