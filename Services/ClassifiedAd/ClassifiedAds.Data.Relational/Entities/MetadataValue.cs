using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class MetadataValue : Entity
{
    public Guid MetadataValueId { get; protected set; }
    public Guid MetadataTypeId { get; protected set; }
    public string Value { get; protected set; }
    public int Order { get; protected set; }
    
    public virtual MetadataType MetadataType { get; protected set; }

    private MetadataValue()
    {
    }

    public MetadataValue(Guid metadataTypeId, string value, int order)
    {
        MetadataValueId = Guid.NewGuid();
        MetadataTypeId = metadataTypeId;
        Value = value;
        Order = order;
    }
    
    public MetadataValue(Guid metadataTypeId, string value, int order, string createdBy)
    {
        MetadataValueId = Guid.NewGuid();
        MetadataTypeId = metadataTypeId;
        Value = value;
        Order = order;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public MetadataValue(Guid metadataValueId, Guid metadataTypeId, string value, int order) : this(metadataTypeId, value, order)
    {
        MetadataValueId = metadataValueId;
    }

    public void Update(string value, int order)
    {
        Value = value;
        Order = order;
    }
    
    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }

    public void SetOrder(int i, string modifiedBy)
    {
        Order = i;
        ModifiedUtc = DateTime.UtcNow;
        ModifiedBy = modifiedBy;
    }
}