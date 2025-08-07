using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class Menu : Entity
{
    public Guid MenuId { get; protected set; }
    public MenuModuleType MenuModule { get; protected set; }
    public MenuPositionType MenuPosition { get; protected set; }
    public string Name { get; protected set; }
    public string Url { get; protected set; }
    public string? ImageUrl { get; protected set; }
    public int Order { get; protected set; }
    
    public virtual ICollection<MenuItem> MenuItems { get; protected set; }
    
    private Menu()
    {
    }
    
    public Menu(MenuModuleType menuModule, MenuPositionType menuPosition, string name, string url, string? imageUrl, string createdBy)
    {
        MenuId = Guid.NewGuid();
        MenuModule = menuModule;
        MenuPosition = menuPosition;
        Name = name;
        Url = url;
        ImageUrl = imageUrl;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
    
    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}