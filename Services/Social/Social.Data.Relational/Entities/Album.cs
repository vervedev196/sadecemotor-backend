using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Social.Data.Relational.Entities;

public class Album : Entity
{
    public Guid AlbumId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public string? Name { get; protected set; }
    public string? Brand { get; protected set; }
    public bool IsDefault { get; protected set; }

    public virtual ICollection<AlbumImage>? Images { get; protected set; }

    private Album()
    {
    }

    public Album(Guid accountId, string? name, string? brand, string? createdBy)
    {
        AlbumId = Guid.NewGuid();
        AccountId = accountId;
        Name = name;
        Brand = brand;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void MarkAsDefault()
    {
        IsDefault = true;
    }
    
    public void UnMarkAsDefault()
    {
        IsDefault = false;
    }

    public void Update(string? name, string? brand, string? modifiedBy)
    {
        Name = name;
        Brand = brand;
        
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}