using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class MenuItem : Entity
{
    public Guid MenuItemId { get; protected set; }
    public Guid MenuId { get; protected set; }
    public MenuItemRelatedDataType RelatedData { get; protected set; }
    public Guid RelatedDataId { get; protected set; }
    public string Name { get; protected set; }
    public string Url { get; protected set; }
    public string? ImageUrl { get; protected set; }
    public int RelationCount { get; protected set; }
    
    public virtual Menu Menu { get; protected set; }

    private MenuItem()
    {
    }

    public MenuItem(Guid menuId, MenuItemRelatedDataType menuItemRelatedData, Guid relatedDataId, string name, string url, string? imageUrl)
    {
        MenuItemId = Guid.NewGuid();
        MenuId = menuId;
        RelatedData = menuItemRelatedData;
        RelatedDataId = relatedDataId;
        Name = name;
        Url = url;
        ImageUrl = imageUrl;
    }
    
    public void SetRelatedData(Guid relatedDataId)
    {
        RelatedDataId = relatedDataId;
    }
    
    public void SetRelationCount(int relationCount)
    {
        RelationCount = relationCount;
    }
    
    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}