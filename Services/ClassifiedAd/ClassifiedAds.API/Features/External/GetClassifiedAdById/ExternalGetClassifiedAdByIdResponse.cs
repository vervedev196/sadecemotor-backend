using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using Newtonsoft.Json;
using SadeceMotor.Shared.Enums;
using Newtonsoft.Json.Converters;
using AccountType = SadeceMotor.Shared.Enums.AccountType;

namespace ClassifiedAds.API.Features.External.GetClassifiedAdById
{
    public class ExternalGetClassifiedAdByIdResponse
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
        public List<ExternalGetClassifiedAdByIdResponsePriceChange> PriceChange { get; set; }
        public ExternalGetClassifiedAdByIdResponseCategory Category { get; set; }
        public ExternalGetClassifiedAdByIdResponseAccount Account { get; set; }
        public ExternalGetClassifiedAdByIdResponseCity City { get; set; }
        public ExternalGetClassifiedAdByIdResponseTown Town { get; set; }
        public ExternalGetClassifiedAdByIdResponseBrand Brand { get; set; }
        public ExternalGetClassifiedAdByIdResponseBrandModel Model { get; set; }
        public List<ExternalGetClassifiedAdByIdResponseMedia> Media { get; set; }
        public List<ExternalGetClassifiedAdByIdResponseMetadata> Metadata { get; set; }
        public List<ExternalGetClassifiedAdByIdResponseMetadata> AdditionalMetadata { get; set; }
    }

    public class ExternalGetClassifiedAdByIdResponseAccount
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public AccountType AccountType { get; set; }
        public string AccountPackage { get; set; }
    }

    public class ExternalGetClassifiedAdByIdResponseBrand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
    }

    public class ExternalGetClassifiedAdByIdResponseBrandModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public ExternalGetClassifiedAdByIdResponseVehicleType VehicleType { get; set; }
    }

    public class ExternalGetClassifiedAdByIdResponseVehicleType
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
    }

    public class ExternalGetClassifiedAdByIdResponseCategory
    {
        public Guid Id { get; set; }
        public CategoryType CategoryType { get; set; }
        public string Name { get; set; }
        public ExternalGetClassifiedAdByIdResponseCategory ParentCategory { get; set; }
    }

    public class ExternalGetClassifiedAdByIdResponseCity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

    public class ExternalGetClassifiedAdByIdResponseTown
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

    public class ExternalGetClassifiedAdByIdResponseMedia
    {
        public Guid Id { get; set; }
        public bool IsCover { get; set; }
        public int Order { get; set; }
        public string Url { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ClassifiedAdMediaType Type { get; set; }
    }

    public class ExternalGetClassifiedAdByIdResponsePriceChange
    {
        public DateTime Date { get; set; }
        public Money Price { get; set; }
        public ClassifiedAdPriceChangeHistory Change { get; set; }
    }

    public class ExternalGetClassifiedAdByIdResponseMetadata
    {
        public Guid Id { get; set; }
        public Guid? MetadataTypeId { get; set; }
        public string? MetadataType { get; set; }
        public Guid? MetadataValueId { get; set; }
        public string? MetadataValue { get; set; }
        public string? Text { get; set; }
    }
}
