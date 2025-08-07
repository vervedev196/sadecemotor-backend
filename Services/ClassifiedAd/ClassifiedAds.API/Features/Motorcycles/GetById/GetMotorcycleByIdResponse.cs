using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.Motorcycles.GetById;

public class GetMotorcycleByIdResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public GetMotorcycleByIdResponseBrand Brand { get; set; }
    public GetMotorcycleByIdResponseBrandModel BrandModel { get; set; }
    public List<GetMotorcycleByIdResponseMetadata> Metadata { get; set; }
}

public class GetMotorcycleByIdResponseBrand
{
    public Guid BrandId { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public string Slug { get; set; }
}

public class GetMotorcycleByIdResponseBrandModel
{
    public Guid BrandModelId { get; set; }
    public Guid BrandId { get; set; }
    public Guid VehicleTypeId { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public string Slug { get; set; }
}

public class GetMotorcycleByIdResponseMetadata
{
    public Guid MetadataTypeId { get; set; }
    public Guid MetadataTypeValueId { get; set; }
}