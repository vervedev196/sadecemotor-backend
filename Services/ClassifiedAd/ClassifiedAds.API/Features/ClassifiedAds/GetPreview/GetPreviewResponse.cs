using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetPreview;

public class GetPreviewResponse
{
    public Guid Id { get; set; }
    public int ClassifiedAdNumber { get; set; }
    public string Slug { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public Money Price { get; set; }
    public CommunicationPreferenceType CommunicationPreference { get; set; }
    public ClassifiedAdStatusType Status { get; set; }
    public GetPreviewResponseCategory Category { get; set; }
    public GetPreviewResponseCity City { get; set; }
    public GetPreviewResponseTown Town { get; set; }
    public GetPreviewResponseBrand Brand { get; set; }
    public GetPreviewResponseBrandModel Model { get; set; }
    public List<GetPreviewResponseMedia> Media { get; set; }
    public List<GetPreviewResponseMetadata> Metadata { get; set; }
    public List<GetPreviewResponseMetadata> AdditionalMetadata { get; set; }
    public List<GetPreviewResponseMetadata> FeaturedMetadata { get; set; }
    public bool HasEdit { get; set; }
}

public class GetPreviewResponseBrand
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public string? NewBrandName { get; set; }
}

public class GetPreviewResponseBrandModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public GetPreviewResponseVehicleType VehicleType { get; set; }
}

public class GetPreviewResponseVehicleType
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
}

public class GetPreviewResponseCategory
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public CategoryType CategoryType { get; set; }
    public Guid MainCategoryId { get; set; }
}

public class GetPreviewResponseCity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetPreviewResponseTown
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetPreviewResponseMedia
{
    public Guid Id { get; set; }
    public bool IsCover { get; set; }
    public int Order { get; set; }
    public string Url { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ClassifiedAdMediaType Type { get; set; }
}


public class GetPreviewResponseMetadata
{
    public Guid Id { get; set; }
    public Guid? MetadataTypeId { get; set; }
    public string? MetadataType { get; set; }
    public Guid? MetadataValueId { get; set; }
    public string? MetadataValue { get; set; }
    public string? Text { get; set; }
}