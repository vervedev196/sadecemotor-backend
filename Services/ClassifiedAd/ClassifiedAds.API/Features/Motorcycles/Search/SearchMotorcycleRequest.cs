using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Motorcycles.Search;

public class SearchMotorcycleRequest : IRequest<PagedResponse<SearchMotorcycleResponse>>
{
    public Guid? BrandId { get; set; }
    public Guid? BrandModelId { get; set; }
    public string SearchTerm { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}