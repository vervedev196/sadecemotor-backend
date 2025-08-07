using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class ClassifiedAdComplaint : Entity
{
    public Guid ClassifiedAdComplaintId { get; protected set; }
    public Guid ClassifiedAdId { get; protected set; }
    public int ReasonTypeId { get; protected set; }
    public string Reason { get; protected set; }
    public ClassifiedAdComplainStatusType Status { get; protected set; }

    public ClassifiedAd ClassifiedAd { get; protected set; }
    
    private ClassifiedAdComplaint()
    {
        
    }

    public ClassifiedAdComplaint(Guid classifiedAdId, int reasonTypeId, string reason, string createdBy)
    {
        ClassifiedAdComplaintId = Guid.NewGuid();
        ClassifiedAdId = classifiedAdId;
        ReasonTypeId = reasonTypeId;
        Reason = reason;
        Status = ClassifiedAdComplainStatusType.Waiting;
        CreatedUtc = DateTime.UtcNow;
        CreatedBy = createdBy;
    }

    public void ChangeStatus(ClassifiedAdComplainStatusType status, string modifiedBy)
    {
        Status = status;
        ModifiedUtc = DateTime.UtcNow;
        ModifiedBy = modifiedBy;
    }

    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}