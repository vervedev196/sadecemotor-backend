using AutoMapper;
using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetBySearchTerm;

public class GetClassifiedAdsBySearchTermResponse
{
    public Guid CategoryId { get; set; }
    public CategoryType CategoryType { get; set; }
    public string CategoryImageUrl { get; set; }
    public List<GetClassifiedAdsBySearchTermResponseItem> Items { get; set; }
    public int Count { get; set; }
    public int Order { get; set; }
}

public class GetClassifiedAdsBySearchTermResponseItem
{
    public int ClassifiedAdNumber { get; set; }
    //public GetClassifiedAdsBySearchTermResponseFiltersQuery Filter { get; set; }
    public string Filter { get; set; }
    public string Slug { get; set; }
    public string Text { get; set; }
    public int? Count { get; set; }
}

public class GetClassifiedAdsBySearchTermResponseFiltersQuery
{
    public CategoryType CategoryType { get; set; }
    public List<Guid>? CategoryIds { get; set; }
    public List<Guid>? BrandIds { get; set; }
    public List<Guid>? BrandModelIds { get; set; }
    public List<Guid>? VehicleTypeIds { get; set; }
    public decimal? MaxPrice { get; set; }
    public ClassifiedAdFilterOrder? OrderBy { get; set; }
}