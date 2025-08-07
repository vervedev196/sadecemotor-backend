using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetRelatedLinks;

public class GetRelatedLinksResponse
{
    public List<RelatedLinkItemResponse> Models { get; set; }
    public List<RelatedLinkItemResponse> Cities { get; set; }
    public List<RelatedLinkItemResponse> Brands { get; set; }
    public List<RelatedLinkItemResponse> EngineTypes { get; set; }
    public List<RelatedLinkItemResponse> MotorcycleTypes { get; set; }
    
}

public class RelatedLinkItemResponse(string name, string query, GetClassifiedAdRelatedQuery queryObject)
{
    public GetClassifiedAdRelatedQuery QueryObject { get; } = queryObject;
    public string Query { get; } = query;
    public string Name { get; } = name;
}

public class GetClassifiedAdRelatedQuery
{
    public string FilterSlug { get; set; }
    public CategoryType CategoryType { get; set; }
    public List<Guid>? BrandIds { get; set; }
    public List<Guid>? BrandModelIds { get; set; }
    public List<Guid>? CityIds { get; set; }
    public List<Guid>? VehicleTypeIds { get; set; }
    public decimal? MaxPrice { get; set; }
    public ClassifiedAdFilterOrder? OrderBy { get; set; }
    public List<MetadataFilterQuery> MetadataFilters { get; set; }
}

public class MetadataFilterQuery
{
    public Guid Id { get; set; }
    public List<Guid> Values { get; set; }
}