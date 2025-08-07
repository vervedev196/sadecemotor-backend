using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.ValueObjects;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.GetById;

public class GetClassifiedAdEditByIdResponse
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
    public List<GetClassifiedAdEditByIdResponsePriceChange> PriceChange { get; set; }
    public GetClassifiedAdEditByIdResponseCategory Category { get; set; }
    public GetClassifiedAdEditByIdResponseAccount Account { get; set; }
    public GetClassifiedAdEditByIdResponseCity City { get; set; }
    public GetClassifiedAdEditByIdResponseTown Town { get; set; }
    public GetClassifiedAdEditByIdResponseBrand Brand { get; set; }
    public GetClassifiedAdEditByIdResponseBrandModel Model { get; set; }
    public List<GetClassifiedAdEditByIdResponseMedia> Media { get; set; }
    public List<GetClassifiedAdEditByIdResponseMetadata> Metadata { get; set; }
    public List<GetClassifiedAdEditByIdResponseMetadata> AdditionalMetadata { get; set; }
    public List<GetClassifiedAdEditByIdResponseMetadata> FeaturedMetadata { get; set; }
    public List<GetClassifiedAdEditByIdResponseAcceleratePackage> AcceleratePackages { get; set; }
}

public class GetClassifiedAdEditByIdResponseAccount
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public AccountType AccountType { get; set; }
    public string AccountPackage { get; set; }
}

public class GetClassifiedAdEditByIdResponseBrand
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
}

public class GetClassifiedAdEditByIdResponseBrandModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public GetClassifiedAdEditByIdResponseVehicleType VehicleType { get; set; }
}

public class GetClassifiedAdEditByIdResponseVehicleType
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
}

public class GetClassifiedAdEditByIdResponseCategory
{
    public Guid Id { get; set; }
    public CategoryType CategoryType { get; set; }
    public string Name { get; set; }
    public GetClassifiedAdEditByIdResponseCategory ParentCategory { get; set; }
}

public class GetClassifiedAdEditByIdResponseCity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetClassifiedAdEditByIdResponseTown
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetClassifiedAdEditByIdResponseMedia
{
    public Guid Id { get; set; }
    public bool IsCover { get; set; }
    public int Order { get; set; }
    public string Url { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ClassifiedAdMediaType Type { get; set; }
}

public class GetClassifiedAdEditByIdResponseMetadata
{
    public Guid Id { get; set; }
    public Guid? MetadataTypeId { get; set; }
    public string? MetadataType { get; set; }
    public Guid? MetadataValueId { get; set; }
    public string? MetadataValue { get; set; }
    public string? Text { get; set; }
}

public class GetClassifiedAdEditByIdResponsePriceChange
{
    public DateTime Date { get; set; }
    public Money Price { get; set; }
    public ClassifiedAdPriceChangeHistory Change { get; set; }
}

public class GetClassifiedAdEditByIdResponseAcceleratePackage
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