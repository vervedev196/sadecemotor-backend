using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Entities;

public class CommunityComplain : Entity
{
    public Guid CommunityComplainId { get; protected set; }
    public Guid CommunityId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public string Reason { get; protected set; }
    public ComplainStatusType Status { get; protected set; }

    public Community Community { get; protected set; }

    public CommunityComplain()
    {
    }

    public CommunityComplain(Guid communityId, Guid accountId, string reason, string createdBy)
    {
        CommunityComplainId = Guid.NewGuid();
        CommunityId = communityId;
        AccountId = accountId;
        Reason = reason;
        Status = ComplainStatusType.Waiting;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
}