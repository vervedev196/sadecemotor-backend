using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class BrandModel : Entity
{
    public Guid BrandModelId { get; protected set; }
    public Guid BrandId { get; protected set; }
    public Guid VehicleTypeId { get; protected set; }
    public string Name { get; protected set; }
    public string ImageUrl { get; protected set; }
    public string Slug { get; protected set; }
    public DateTime? LastClassifiedAdDate { get; protected set; }

    public virtual Brand Brand { get; protected set; }
    public virtual VehicleType VehicleType { get; protected set; }

    private BrandModel()
    {
    }

    public BrandModel(Guid brandId, string name, string imageUrl, string createdBy)
    {
        BrandModelId = Guid.NewGuid();
        BrandId = brandId;
        Name = name;
        ImageUrl = imageUrl;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public BrandModel(Guid brandId, Guid vehicleTypeId, string name, string imageUrl, string slug, string createdBy)
        : this(brandId, name, imageUrl, createdBy)
    {
        VehicleTypeId = vehicleTypeId;
        Slug = slug;
    }

    public BrandModel(Guid brandModelId, Guid brandId, Guid vehicleTypeId, string name, string imageUrl,
        string createdBy, string slug)
        : this(brandId, vehicleTypeId, name, imageUrl, createdBy, slug)
    {
        BrandModelId = brandModelId;
        Slug = slug;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void Update(string name, string slug, string modifiedBy)
    {
        Name = name;
        Slug = slug;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void UpdateImageUrl(string imageUrl, string modifiedBy)
    {
        ImageUrl = imageUrl;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void SetLastClassifiedAdDate(DateTime? lastClassifiedAdDate, string modifiedBy)
    {
        LastClassifiedAdDate = lastClassifiedAdDate;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void UpdateImageUrl(string newImageUrl)
    {
        ImageUrl = newImageUrl;
    }

    public void Delete(string deletedBy)
    {
        DeletedUtc = DateTime.UtcNow;
        DeletedBy = deletedBy;
    }

    public void UpdateVehicleTypeId(Guid vehicleTypeVehicleTypeId, string modifiedBy)
    {
        VehicleTypeId = vehicleTypeVehicleTypeId;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}