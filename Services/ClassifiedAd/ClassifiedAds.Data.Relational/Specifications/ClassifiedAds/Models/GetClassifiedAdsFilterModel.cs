using ClassifiedAds.Data.Relational.Enums;
using Newtonsoft.Json;
using SadeceMotor.Shared.Converters;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds.Models;

public class GetClassifiedAdsFilterModel
{
    public string SearchTerm { get; set; }
    public CategoryType? CategoryType { get; set; }
    public AcceleratePlace? AcceleratePlace { get; set; }
    public Guid? CategoryId { get; set; }
    public string? FilterSlug { get; set; }
    public List<Guid>? BrandIds { get; set; }
    public List<string>? BrandSlugs { get; set; }
    public List<Guid>? BrandModelIds { get; set; }
    public List<string>? BrandModelSlugs { get; set; }
    public List<Guid>? VehicleTypeIds { get; set; }
    public List<Guid>? CityIds { get; set; }
    public List<Guid>? TownIds { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public List<GetFilteredClassifiedAdsRequestMetadata>? MetadataFilters { get; set; }
    public bool HasImage { get; set; }
    public bool HasVideo { get; set; }
    public bool HasEngineVideo { get; set; }
    public bool OnlyIndividualSeller { get; set; }
    public ClassifiedAdFilterOrder? OrderBy { get; set; }
}

public class GetFilteredClassifiedAdsRequestMetadata
{
    [JsonConverter(typeof(GuidConverter))]
    public Guid? MetadataTypeId { get; set; }
    public string? TypeSlug { get; set; }
    public List<string>? MetadataValueSlugs { get; set; }
    [JsonConverter(typeof(GuidListConverter))]
    public List<Guid?>? MetadataValueIds { get; set; }
    public int? NumericMinValue { get; set; }
    public int? NumericMaxValue { get; set; }
}