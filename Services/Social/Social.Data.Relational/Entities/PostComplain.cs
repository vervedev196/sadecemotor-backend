using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Entities;

public class PostComplain : Entity
{
    public Guid PostComplainId { get; set; }
    public Guid PostId { get; set; }
    public Guid AccountId { get; set; }
    public string Reason { get; protected set; }
    public ComplainStatusType Status { get; protected set; }

    public Post Post { get; protected set; }
    
    private PostComplain()
    {
    }

    public PostComplain(Guid postId, Guid accountId, string reason, string createdBy)
    {
        PostComplainId = Guid.NewGuid();
        PostId = postId;
        AccountId = accountId;
        Reason = reason;
        Status = ComplainStatusType.Waiting;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
}