using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class MetadataTypeGroup : Entity
{
    public Guid MetadataTypeGroupId { get; protected set; }
    public string Name { get; protected set; }
    public int Order { get; protected set; }

    public virtual ICollection<MetadataType> MetadataTypes { get; protected set; }

    private MetadataTypeGroup()
    {
    }

    public MetadataTypeGroup(string name, int order, string createdBy)
    {
        MetadataTypeGroupId = Guid.NewGuid();
        Name = name;
        Order = order;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
    
    public void Update(string name)
    {
        Name = name;
    }

    public void ChangeOrder(int order)
    {
        Order = order;
    }
}