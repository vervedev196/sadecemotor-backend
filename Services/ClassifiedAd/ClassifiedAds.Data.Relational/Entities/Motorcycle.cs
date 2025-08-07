using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class Motorcycle : Entity
{
    public Guid MotorcycleId { get; protected set; }
    public string Name { get; protected set; }
    public Guid BrandId { get; protected set; }
    public Guid BrandModelId { get; protected set; }
    public string Slug { get; protected set; }
    public virtual Brand Brand { get; protected set; }
    public virtual BrandModel BrandModel { get; protected set; }
    public ICollection<MotorcycleMetadataTypeValue> MetadataTypeValues { get; protected set; }
    public ICollection<MotorcycleEditorReview> MotorcycleEditorReviews { get; protected set; }


    private Motorcycle()
    {
    }
    
    public Motorcycle(string name, Guid brandId, Guid brandModelId, string createdBy, string slug)
    {
        MotorcycleId = Guid.NewGuid();
        Name = name;
        BrandId = brandId;
        BrandModelId = brandModelId;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
        Slug = slug;
    }

    public void Delete(string deletedBy)
    {
        DeletedUtc = DateTime.UtcNow;
        DeletedBy = deletedBy;
    }

    public void Update(string name, Guid brandId, Guid brandModelId, string modifiedBy, string slug)
    {
        Name = name;
        BrandId = brandId;
        BrandModelId = brandModelId;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
        Slug = slug;
    }
}