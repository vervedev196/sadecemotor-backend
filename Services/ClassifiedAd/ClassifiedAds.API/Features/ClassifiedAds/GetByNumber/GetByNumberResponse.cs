using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetByNumber;

public class GetByNumberResponse
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public int ClassifiedAdNumber { get; set; }
    public string Slug { get; set; }
    public string ShareUrl { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public Money Price { get; set; }
    public DateTime ApprovedAt { get; set; }
    public CommunicationPreferenceType CommunicationPreference { get; set; }
    public ClassifiedAdStatusType Status { get; set; }
    public List<GetByNumberResponsePriceChange> PriceChange { get; set; }
    public DateTime? FavoriteDate { get; set; }
    public Money? FavoriteDatePrice { get; set; }
    public GetByNumberResponseCategory Category { get; set; }
    public GetByNumberResponseCity City { get; set; }
    public GetByNumberResponseTown Town { get; set; }
    public GetByNumberResponseBrand Brand { get; set; }
    public GetByNumberResponseBrandModel Model { get; set; }
    public List<GetByNumberResponseMedia> Media { get; set; }
    public List<GetByNumberResponseMetadata> Metadata { get; set; }
    public List<GetByNumberResponseMetadata> AdditionalMetadata { get; set; }
    public List<GetByNumberResponseMetadata> FeaturedMetadata { get; set; }
    public List<GetByNumberResponseAcceleratePackage> AcceleratePackages { get; set; }

    public GetByNumberResponse Clone()
    {
        return (GetByNumberResponse)this.MemberwiseClone();
    }
}

public class GetByNumberResponseBrand
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string ImageUrl { get; set; }
}

public class GetByNumberResponseBrandModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public GetByNumberResponseVehicleType VehicleType { get; set; }
    public string Slug { get; set; }
}

public class GetByNumberResponseVehicleType
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
}

public class GetByNumberResponseCategory
{
    public Guid Id { get; set; }
    public CategoryType CategoryType { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
}

public class GetByNumberResponseCity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetByNumberResponseTown
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetByNumberResponseMedia
{
    public Guid Id { get; set; }
    public bool IsCover { get; set; }
    public int Order { get; set; }
    public string Url { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ClassifiedAdMediaType Type { get; set; }
}


public class GetByNumberResponseMetadata
{
    public Guid Id { get; set; }
    public Guid? MetadataTypeId { get; set; }
    public string? MetadataType { get; set; }
    public Guid? MetadataValueId { get; set; }
    public string? MetadataValue { get; set; }
    public string? Text { get; set; }
}

public class GetByNumberResponsePriceChange
{
    public DateTime Date { get; set; }
    public Money Price { get; set; }
    public ClassifiedAdPriceChangeHistory Change { get; set; }
}

public class GetByNumberResponseAcceleratePackage
{
    public Guid Id { get; protected set; }
    public Money Price { get; protected set; }
    public AcceleratePlace AcceleratePlace { get; protected set; }
    public DateTime StartDate { get; protected set; }
    public DateTime EndDate { get; protected set; }
    public ClassifiedAdAcceleratePackagePeriod Period { get; protected set; }
    public ClassifiedAdAcceleratePackageStatus Status { get; set; }
    public string ClassifiedAdAcceleratePackageName { get; set; }
}