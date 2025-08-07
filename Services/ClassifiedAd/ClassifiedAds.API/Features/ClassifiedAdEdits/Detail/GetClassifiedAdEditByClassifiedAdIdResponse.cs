using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.ValueObjects;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.Detail;

public class GetClassifiedAdEditByClassifiedAdIdResponse
{
    public Guid Id { get; set; }
    public int ClassifiedAdNumber { get; set; }
    [JsonIgnore] public Guid CustomerId { get; set; }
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
    public ClassifiedAdChangeStatusType Status { get; set; }
    public List<GetClassifiedAdEditByClassifiedAdIdResponsePriceChange> PriceChange { get; set; }
    public GetClassifiedAdEditByClassifiedAdIdResponseCategory Category { get; set; }
    public GetClassifiedAdEditByClassifiedAdIdResponseAccount Account { get; set; }
    public GetClassifiedAdEditByClassifiedAdIdResponseCity City { get; set; }
    public GetClassifiedAdEditByClassifiedAdIdResponseTown Town { get; set; }
    public GetClassifiedAdEditByClassifiedAdIdResponseBrand Brand { get; set; }
    public GetClassifiedAdEditByClassifiedAdIdResponseBrandModel Model { get; set; }
    public List<GetClassifiedAdEditByClassifiedAdIdResponseMedia> Media { get; set; }
    public List<GetClassifiedAdEditByClassifiedAdIdResponseMetadata> Metadata { get; set; }
    public List<GetClassifiedAdEditByClassifiedAdIdResponseMetadata> AdditionalMetadata { get; set; }
    public List<GetClassifiedAdEditByClassifiedAdIdResponseMetadata> FeaturedMetadata { get; set; }
    public List<GetClassifiedAdEditByClassifiedAdIdResponseAcceleratePackage> AcceleratePackages { get; set; }
}

public class GetClassifiedAdEditByClassifiedAdIdResponseAccount
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public AccountType AccountType { get; set; }
    public string AccountPackage { get; set; }
}

public class GetClassifiedAdEditByClassifiedAdIdResponseBrand
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
}

public class GetClassifiedAdEditByClassifiedAdIdResponseBrandModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public GetClassifiedAdEditByClassifiedAdIdResponseVehicleType VehicleType { get; set; }
}

public class GetClassifiedAdEditByClassifiedAdIdResponseVehicleType
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
}

public class GetClassifiedAdEditByClassifiedAdIdResponseCategory
{
    public Guid Id { get; set; }
    public CategoryType CategoryType { get; set; }
    public string Name { get; set; }
    public GetClassifiedAdEditByClassifiedAdIdResponseCategory ParentCategory { get; set; }
}

public class GetClassifiedAdEditByClassifiedAdIdResponseCity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetClassifiedAdEditByClassifiedAdIdResponseTown
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetClassifiedAdEditByClassifiedAdIdResponseMedia
{
    public Guid Id { get; set; }
    public bool IsCover { get; set; }
    public int Order { get; set; }
    public string Url { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ClassifiedAdMediaType Type { get; set; }
}

public class GetClassifiedAdEditByClassifiedAdIdResponseMetadata
{
    public Guid Id { get; set; }
    public Guid? MetadataTypeId { get; set; }
    public string? MetadataType { get; set; }
    public Guid? MetadataValueId { get; set; }
    public string? MetadataValue { get; set; }
    public string? Text { get; set; }
}

public class GetClassifiedAdEditByClassifiedAdIdResponsePriceChange
{
    public DateTime Date { get; set; }
    public Money Price { get; set; }
    public ClassifiedAdPriceChangeHistory Change { get; set; }
}

public class GetClassifiedAdEditByClassifiedAdIdResponseAcceleratePackage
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