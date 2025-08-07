using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class MetadataTypeConfig : Entity
{
    public Guid MetadataTypeConfigId { get; protected set; }
    public MetadataConstantType ConstantType { get; protected set; }
    public Guid MetadataTypeId { get; protected set; }
    public bool ShowInList { get; protected set; }
    public int Order { get; protected set; }
    
    public MetadataType MetadataType { get; protected set; }

    private MetadataTypeConfig()
    {
    }

    public MetadataTypeConfig(MetadataConstantType type, Guid metadataTypeId, bool showInList, int order, string createdBy)
    {
        MetadataTypeConfigId = Guid.NewGuid();
        ConstantType = type;
        MetadataTypeId = metadataTypeId;
        ShowInList = showInList;
        Order = order;
        CreatedUtc = DateTime.UtcNow;
        CreatedBy = createdBy;
    }

    public MetadataTypeConfig(Guid metadataTypeConfigId, MetadataConstantType type, Guid metadataTypeId, bool showInList, int order,
        string createdBy):this(type, metadataTypeId, showInList, order, createdBy)
    {
        MetadataTypeConfigId = metadataTypeConfigId;
    }
}