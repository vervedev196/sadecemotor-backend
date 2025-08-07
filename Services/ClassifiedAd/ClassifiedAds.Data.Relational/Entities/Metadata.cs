using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class Metadata : Entity
{
    public Guid MetadataId { get; protected set; }
    public Guid ClassifiedAdId { get; protected set; }
    public Guid? MetadataTypeId { get; protected set; }
    public Guid? MetadataValueId { get; protected set; }
    public string? Text { get; protected set; }
    public MetadataFormType MetadataFormType { get; set; }

    public virtual ClassifiedAd ClassifiedAd { get; protected set; }
    public virtual MetadataType Type { get; protected set; }
    public virtual MetadataValue Value { get; protected set; }

    private Metadata()
    {
    }

    public Metadata(Guid classifiedAdId, string createdBy)
    {
        MetadataId = Guid.NewGuid();
        ClassifiedAdId = classifiedAdId;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public Metadata(Guid classifiedAdId, Guid metadataTypeId, Guid? metadataValueId, string? textValue, MetadataFormType formType, string createdBy) 
        : this(classifiedAdId, createdBy)
    {
        MetadataTypeId = metadataTypeId;
        MetadataValueId = metadataValueId;
        Text = textValue;
        MetadataFormType = formType;
    }
    
    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}