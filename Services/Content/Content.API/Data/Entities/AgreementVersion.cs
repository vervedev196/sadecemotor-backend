using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class AgreementVersion : Entity
{
    public Guid AgreementVersionId { get; protected set; }
    public Guid AgreementId { get; protected set; }
    public string Content { get; protected set; }
    public int VersionNumber { get; protected set; }
    public AgreementStatusType Status { get; set; }
    public DateTime? StartDate { get; protected set; }
    public DateTime? EndDate { get; protected set; }

    public virtual Agreement Agreement { get; set; }

    private AgreementVersion()
    {
    }

    public AgreementVersion(Guid agreementId, string content, int versionNumber, AgreementStatusType status, string createdBy)
    {
        AgreementVersionId = Guid.NewGuid();
        AgreementId = agreementId;
        Content = content;
        VersionNumber = versionNumber;
        Status = status;
        if (status == AgreementStatusType.Active)
            StartDate = DateTime.UtcNow;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void Update(string content, AgreementStatusType status, string modifiedBy)
    {
        if (Status == AgreementStatusType.Passive)
        {
            Content = content;
            Status = status;

            ModifiedBy = modifiedBy;
            ModifiedUtc = DateTime.UtcNow;
        }
        else
        {
            //Aktif ise veya eski versiyon ise düzenlemeye izin vermeyeceğiz.
        }
        
        if (status == AgreementStatusType.Active)
        {
            StartDate = DateTime.UtcNow;
        }
        else if (status == AgreementStatusType.Ended)
        {
            EndDate = DateTime.UtcNow;
        }
    }

    public void SetEndedStatus(string modifiedBy)
    {
        Status = AgreementStatusType.Ended;
        EndDate = DateTime.UtcNow;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}