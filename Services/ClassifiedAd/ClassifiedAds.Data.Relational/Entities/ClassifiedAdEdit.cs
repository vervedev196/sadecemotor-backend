using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.ValueObjects;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Data.Relational.Entities;

public class ClassifiedAdEdit : Entity
{
    public Guid ClassifiedAdEditId { get; protected set; }
    public Guid ClassifiedAdId { get; protected set; }
    public ClassifiedAdEditData? Data { get; protected set; }
    public ClassifiedAdEditImageData? MediaData { get; protected set; }
    public ClassifiedAdChangeStatusType ChangeStatusType { get; protected set; }
    public string? ApprovedBy { get; protected set; }
    public DateTime? ApprovedUtc { get; protected set; }
    public string? RejectedBy { get; protected set; }
    public DateTime? RejectedUtc { get; protected set; }
    public string? RejectedReason { get; protected set; }

    public virtual ClassifiedAd ClassifiedAd { get; protected set; }
    public virtual ICollection<ClassifiedAdEditMedia>? ClassifiedAdEditMedias { get; protected set; }

    private ClassifiedAdEdit()
    {
    }

    public ClassifiedAdEdit(Guid classifiedAdId, ClassifiedAdEditData data, string createdBy)
    {
        ClassifiedAdEditId = Guid.NewGuid();
        ClassifiedAdId = classifiedAdId;
        Data = data;
        ChangeStatusType = ClassifiedAdChangeStatusType.WaitingForReview;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public ClassifiedAdEdit(Guid classifiedAdId, ClassifiedAdEditImageData mediaData, string createdBy)
    {
        ClassifiedAdEditId = Guid.NewGuid();
        ClassifiedAdId = classifiedAdId;
        MediaData = mediaData;
        ChangeStatusType = ClassifiedAdChangeStatusType.WaitingForReview;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void Approve(string approvedBy)
    {
        ChangeStatusType = ClassifiedAdChangeStatusType.Accepted;
        ApprovedBy = approvedBy;
        ApprovedUtc = DateTime.UtcNow;
    }

    public void Reject(string rejectedBy, string reason)
    {
        ChangeStatusType = ClassifiedAdChangeStatusType.Rejected;
        RejectedReason = reason;
        RejectedBy = rejectedBy;
        RejectedUtc = DateTime.UtcNow;
    }

    public void UpdateStatusType(ClassifiedAdChangeStatusType statusType)
    {
        ChangeStatusType = statusType;
    }

    public void Update(ClassifiedAdEditData? data, ClassifiedAdChangeStatusType statusType)
    {
        Update(data, null, statusType);
    }

    public void Update(ClassifiedAdEditData? data, ClassifiedAdEditImageData? mediaData, ClassifiedAdChangeStatusType statusType)
    {
        Data = data;
        MediaData = mediaData;
        ChangeStatusType = statusType;
    }

    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }

    public bool CheckEditExist()
    {
        if (Data != null)
        {
            foreach (var metadata in ClassifiedAd.Metadata.Where(w => w.MetadataFormType == MetadataFormType.Detail))
            {
                var type = Data.ClassifiedAdMetadataEdits.FirstOrDefault(w => w.MetadataTypeId == metadata.MetadataTypeId);
                if (type == null)
                {
                    continue;
                }

                if ((type.MetadataValueId != null && type.MetadataValueId != metadata.Value.MetadataValueId) || type.Value != metadata.Text)
                {
                    return true;
                }
            }

            foreach (var metadataGroup in ClassifiedAd.Metadata.Where(w => w.MetadataFormType == MetadataFormType.AdditionalDetail).GroupBy(g => g.MetadataTypeId))
            {
                var metadataTypeId = metadataGroup.Key;
                var originalValues = metadataGroup
                    .Select(m => m.MetadataValueId?.ToString() ?? m.Text ?? string.Empty)
                    .ToList();

                var editedValues = Data.ClassifiedAdMetadataEdits
                    .Where(m => m.MetadataTypeId == metadataTypeId)
                    .Select(m => m.MetadataValueId?.ToString() ?? m.Value ?? string.Empty)
                    .ToList();

                var originalSet = new HashSet<string>(originalValues);
                var editedSet = new HashSet<string>(editedValues);

                if (!originalSet.SetEquals(editedSet))
                {
                    return true;
                }
            }

            if (
                Data.Title != ClassifiedAd.Title ||
                Data.Description != ClassifiedAd.Description ||
                Data.CommunicationPreference != ClassifiedAd.CommunicationPreference ||
                Data.Price.Amount != ClassifiedAd.Price.Amount ||
                Data.Price.Currency != ClassifiedAd.Price.Currency ||
                Data.CityId != ClassifiedAd.CityId ||
                Data.TownId != ClassifiedAd.TownId ||
                Data.BrandId != ClassifiedAd.BrandId ||
                Data.BrandModelId != ClassifiedAd.BrandModelId
            )
            {
                return true;
            }
        }

        return ClassifiedAdEditMedias != null;
    }
}