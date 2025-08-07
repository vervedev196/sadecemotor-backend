using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetClassifiedAds;

public class ClassifiedAdsResponse
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public int ClassifiedAdNumber { get; set; }
    public string Slug { get; set; }
    public string? FilterSlug { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public Money Price { get; set; }
    public DateTime ApprovedAt { get; set; }
    public GetFilteredClassifiedAdsCity City { get; set; }
    public List<GetFilteredClassifiedAdsMetadata> Metadata { get; set; }
    public List<AcceleratePlace> AcceleratePlaces { get; set; }
}

public class GetFilteredClassifiedAdsCity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetFilteredClassifiedAdsMetadata
{
    public Guid Id { get; set; }
    public Guid MetadataTypeId { get; set; }
    public string MetadataType { get; set; }
    public Guid? MetadataValueId { get; set; }
    public string? MetadataValue { get; set; }
}

public class FiltersResponse
{
    public GetClassifiedAdsFilterModel FilterRequestObject { get; set; }
    public List<FilterCategoryModel> Categories { get; set; }    
    public List<FiltersBrandModel> Brands { get; set; }    
    public List<FiltersCityModel> Cities { get; set; }   
    public List<FiltersValueCountModel> VehicleTypes { get; set; }   
    public FiltersPriceModel Price { get; set; }
    public List<FiltersMeta> Metadata { get; set; }
}

public class FilterCategoryModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public CategoryType CategoryType { get; set; }
    public List<FilterCategoryModel> ChildCategories { get; set; }
    public DateTime? LastListingDate { get; set; }
}

public class FiltersMeta
{
    public Guid Id { get; set; }
    public Guid TypeId { get; set; }
    public int Order { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string Label { get; set; }
    public string Placeholder { get; set; }
    public ControlType ControlType { get; set; }
    public bool MultipleSelection { get; set; }
    public string? Mask { get; set; }
    public MaskType MaskType { get; set; }
    public string? Suffix { get; set; }
    public List<FiltersValueModel> Values { get; set; }
    public List<MetadataFormValidation> ValidationRules { get; set; }
}

public class FiltersValueModel
{
    public Guid Id { get; set; }
    public string Value { get; set; }
    public string Slug { get; set; }
}

public class FiltersValueCountModel
{
    public Guid Id { get; set; }
    public string Value { get; set; }
    public int DataCount { get; set; }
    public string Slug { get; set; }
    public DateTime? LastListingDate { get; set; }
}

public class FiltersCityModel
{
    public Guid Id { get; set; }
    public string Value { get; set; }
    public int DataCount { get; set; }
    public List<FiltersValueCountModel> SubValues { get; set; }
    public string Slug { get; set; }
    public DateTime? LastListingDate { get; set; }
}

public class FiltersBrandModel
{
    public Guid Id { get; set; }
    public string Value { get; set; }
    public int DataCount { get; set; }
    public List<FiltersValueCountModel> SubValues { get; set; }
    public string Slug { get; set; }
    public DateTime? LastListingDate { get; set; }
}

public class FiltersPriceModel
{
    public Money MinPrice { get; set; } = new Money(1000);
    public Money MaxPrice { get; set; }  = new Money(1000000);
}