using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class MotorcycleMetadataTypeValue : Entity
{
    public Guid MotorcycleMetadataTypeValueId { get; protected set; }
    public Guid MotorcycleId { get; protected set; }
    public Guid MetadataTypeId { get; protected set; }
    public Guid? MetadataValueId { get; protected set; }
    public string ValueText { get; protected set; }
    
    public Motorcycle Motorcycle  { get; protected set; }
    public MetadataType MetadataType  { get; protected set; }
    public MetadataValue MetadataValue  { get; protected set; }
    
    
    private MotorcycleMetadataTypeValue()
        {
            
        }

    public MotorcycleMetadataTypeValue(Guid motorcycleId, Guid metadataTypeId, Guid? metadataValueId, string createdBy)
    {
        MotorcycleMetadataTypeValueId = Guid.NewGuid();
        MotorcycleId = motorcycleId;
        MetadataTypeId = metadataTypeId;
        MetadataValueId = metadataValueId;
        ValueText = String.Empty;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
    
    public void Update(Guid metadataValueId, string modifiedBy)
    {
        MetadataValueId = metadataValueId;
        ModifiedUtc = DateTime.UtcNow;
        ModifiedBy = modifiedBy;
    }
    
    
}