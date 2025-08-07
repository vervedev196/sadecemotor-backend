using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using Newtonsoft.Json;
using SadeceMotor.Shared.Enums;
using Newtonsoft.Json.Converters;
using AccountType = SadeceMotor.Shared.Enums.AccountType;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetById;

public class GetClassifiedAdByIdResponse
{
    public Guid Id { get; set; }
    public int ClassifiedAdNumber { get; set; }
    public string Slug { get; set; }
    public string ShareUrl { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public Money Price { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public string ApprovedBy { get; set; }
    public string Reason { get; set; }
    public int ImpressionCount { get; set; }
    public int ComplaintCount { get; set; }
    public int FavoriteCount { get; set; }
    public int? RemainingDayCount { get; set; }
    public DateTime? PublicationEndDate { get; set; }
    public CommunicationPreferenceType CommunicationPreference { get; set; }
    public ClassifiedAdStatusType Status { get; set; }
    public List<GetClassifiedAdByIdResponsePriceChange> PriceChange { get; set; }
    public GetClassifiedAdByIdResponseCategory Category { get; set; }
    public GetClassifiedAdByIdResponseAccount Account { get; set; }
    public GetClassifiedAdByIdResponseCity City { get; set; }
    public GetClassifiedAdByIdResponseTown Town { get; set; }
    public GetClassifiedAdByIdResponseBrand Brand { get; set; }
    public GetClassifiedAdByIdResponseBrandModel Model { get; set; }
    public List<GetClassifiedAdByIdResponseMedia> Media { get; set; }
    public List<GetClassifiedAdByIdResponseMetadata> Metadata { get; set; }
    public List<GetClassifiedAdByIdResponseMetadata> AdditionalMetadata { get; set; }
    public List<GetClassifiedAdByIdResponseMetadata> FeaturedMetadata { get; set; }
    public List<GetClassifiedAdByIdResponseAcceleratePackage> AcceleratePackages { get; set; }
}

public class GetClassifiedAdByIdResponseAccount
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public AccountType AccountType { get; set; }
    public string AccountPackage { get; set; }
}

public class GetClassifiedAdByIdResponseBrand
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
}

public class GetClassifiedAdByIdResponseBrandModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public GetClassifiedAdByIdResponseVehicleType VehicleType { get; set; }
}

public class GetClassifiedAdByIdResponseVehicleType
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
}

public class GetClassifiedAdByIdResponseCategory
{
    public Guid Id { get; set; }
    public CategoryType CategoryType { get; set; }
    public string Name { get; set; }
    public GetClassifiedAdByIdResponseCategory ParentCategory { get; set; }
}

public class GetClassifiedAdByIdResponseCity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetClassifiedAdByIdResponseTown
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetClassifiedAdByIdResponseMedia
{
    public Guid Id { get; set; }
    public bool IsCover { get; set; }
    public int Order { get; set; }
    public string Url { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ClassifiedAdMediaType Type { get; set; }
}

public class GetClassifiedAdByIdResponseMetadata
{
    public Guid Id { get; set; }
    public Guid? MetadataTypeId { get; set; }
    public string? MetadataType { get; set; }
    public Guid? MetadataValueId { get; set; }
    public string? MetadataValue { get; set; }
    public string? Text { get; set; }
}

public class GetClassifiedAdByIdResponsePriceChange
{
    public DateTime Date { get; set; }
    public Money Price { get; set; }
    public ClassifiedAdPriceChangeHistory Change { get; set; }
}

public class GetClassifiedAdByIdResponseAcceleratePackage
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