namespace ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.GetById;

public class GetMotorcycleMetadataTypeValuesByIdResponse
{
    public Guid MotorcycleMetadataTypeValueId { get; set; }
    public GetMotorcycleMetadataTypeValuesByIdResponseMotorcycle Motorcycle { get; set; }
    public GetMotorcycleMetadataTypeValuesByIdResponseMetadataType MetadataType { get; set; }
    public GetMotorcycleMetadataTypeValuesByIdResponseMetadataValue MetadataValue { get; set; }
}

// Motorcycle

#region Motorcycle

public class GetMotorcycleMetadataTypeValuesByIdResponseMotorcycle
{
    public Guid MotorcycleId { get; set; }
    public string Name { get; set; }
    public GetMotorcycleMetadataTypeValuesByIdResponseBrand Brand { get; set; }
    public GetMotorcycleMetadataTypeValuesByIdResponseBrandModel BrandModel { get; set; }
}

public class GetMotorcycleMetadataTypeValuesByIdResponseBrand
{
    public Guid BrandId { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public int? FeaturedOrder { get; set; }
}

public class GetMotorcycleMetadataTypeValuesByIdResponseBrandModel
{
    public Guid BrandModelId { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public GetMotorcycleMetadataTypeValuesByIdResponseVehicleType VehicleType { get; set; }
}

public class GetMotorcycleMetadataTypeValuesByIdResponseVehicleType
{
    public Guid VehicleTypeId { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
}

#endregion

// MetadataType

#region MetadataType

public class GetMotorcycleMetadataTypeValuesByIdResponseMetadataType
{
    public Guid MetadataTypeId { get; set; }
    public string Name { get; set; }
    public string? Suffix { get; set; }
    public GetMotorcycleMetadataTypeValuesByIdResponseMetadataTypeGroup MetadataTypeGroup { get; set; }
}

public class GetMotorcycleMetadataTypeValuesByIdResponseMetadataTypeGroup
{
    public Guid MetadataTypeGroupId { get; set; }
    public string Name { get; set; }
}

#endregion

// MetadataValue

#region MetadataValue

public class GetMotorcycleMetadataTypeValuesByIdResponseMetadataValue
{
    public Guid MetadataValueId { get; set; }
    public string Value { get; set; }
    public int Order { get; set; }
}

#endregion