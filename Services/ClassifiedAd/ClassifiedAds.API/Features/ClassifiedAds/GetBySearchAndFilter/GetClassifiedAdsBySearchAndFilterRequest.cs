using ClassifiedAds.Data.ElasticSearch.Entities;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetBySearchAndFilter;

public class GetClassifiedAdsBySearchAndFilterRequest() : IRequest<PagedResponse<GetClassifiedAdsBySearchAndFilterResponse>>
{
    public string? SearchTerm { get; set; }
    public Guid? CategoryId { get; set; }
    public ElasticCategoryType? CategoryType { get; set; }
    public Guid? CityId { get; set; }
    public Guid? TownId { get; set; }
    public Guid? BrandId { get; set; }
    public Guid? ModelId { get; set; }
    public List<ElasticAcceleratePlace>? AcceleratePlaces { get; set; }
    public ElasticClassifiedAdStatusType? ClassifiedAdStatus { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}