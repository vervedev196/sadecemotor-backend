using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class MetadataType : Entity
{
    public Guid MetadataTypeId { get; protected set; }
    public Guid CategoryId { get; protected set; }
    public Guid? MetadataTypeGroupId { get; protected set; }
    public string Name { get; protected set; }
    public string? Suffix { get; protected set; }
    
    public virtual Category Category { get; protected set; }
    public virtual ICollection<MetadataValue> MetadataValues { get; protected set; }
    public virtual ICollection<MetadataForm> MetadataForms { get; protected set; }
    public virtual MetadataTypeConfig MetadataTypeConfig { get; protected set; }
    public virtual MetadataTypeGroup MetadataTypeGroup { get; protected set; }

    private MetadataType()
    {
    }

    public MetadataType(Guid categoryId, string name, string? suffix)
    {
        MetadataTypeId = Guid.NewGuid();
        CategoryId = categoryId;
        Name = name;
        Suffix = suffix;
    }
    public MetadataType(Guid metadataTypeId, Guid categoryId, Guid? groupId, string name, string? suffix, string createdBy)
    {
        MetadataTypeId = Guid.NewGuid();
        CategoryId = categoryId;
        MetadataTypeGroupId = groupId;
        Name = name;
        Suffix = suffix;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public MetadataType(Guid metadataTypeId, Guid categoryId, string name, string? suffix) : this(categoryId, name, suffix)
    {
        MetadataTypeId = metadataTypeId;
    }
}