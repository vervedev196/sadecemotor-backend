using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.Data.Relational.Entities;

public class VehicleType : IEntity
{
    public Guid VehicleTypeId { get; protected set; }
    public string Name { get; protected set; }
    public string ImageUrl { get; protected set; }
    public DateTime? LastClassifiedAdDate { get; protected set; }

    public virtual ICollection<BrandModel> BrandModels { get; protected set; }

    private VehicleType()
    {
    }

    public VehicleType(string name, string imageUrl)
    {
        VehicleTypeId = Guid.NewGuid();
        Name = name;
        ImageUrl = imageUrl;
    }

    public VehicleType(Guid vehicleTypeId, string name, string imageUrl) : this(name, imageUrl)
    {
        VehicleTypeId = vehicleTypeId;
    }
    
    public void Update(string name, string imageUrl)
    {
        Name = name;
        ImageUrl = imageUrl;
    }
    
    public void SetLastClassifiedAdDate(DateTime? lastClassifiedAdDate)
    {
        LastClassifiedAdDate = lastClassifiedAdDate;
    }
}