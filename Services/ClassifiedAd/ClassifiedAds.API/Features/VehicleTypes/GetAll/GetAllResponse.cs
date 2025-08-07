using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.VehicleTypes.GetAll;

public class GetAllResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
}