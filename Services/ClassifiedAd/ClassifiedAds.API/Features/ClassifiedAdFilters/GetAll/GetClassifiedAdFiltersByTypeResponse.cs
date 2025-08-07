using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAdFilters.GetAll;

public class GetClassifiedAdFiltersByTypeResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public GetClassifiedAdFiltersQuery Query { get; set; }
    public string ImageUrl { get; set; }
}

public class GetClassifiedAdFiltersQuery
{
    public CategoryType CategoryType { get; set; }
    public List<Guid>? BrandIds { get; set; }
    public List<Guid>? BrandModelIds { get; set; }
    public List<Guid>? VehicleTypeIds { get; set; }
    public decimal? MaxPrice { get; set; }
    public ClassifiedAdFilterOrder? OrderBy { get; set; }
}