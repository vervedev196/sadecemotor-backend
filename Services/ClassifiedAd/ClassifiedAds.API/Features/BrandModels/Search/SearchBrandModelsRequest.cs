using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.BrandModels.Search;

public class SearchBrandModelsRequest(Guid? brandId, string? searchTerm, int pageIndex, int pageSize) : IRequest<PagedResponse<SearchBrandModelsResponse>>
{
    public Guid? BrandId { get; } = brandId;
    public string? SearchTerm { get; } = searchTerm;
    public int PageIndex { get; } = pageIndex >= 0 ? pageIndex : 1;
    public int PageSize { get; } = pageSize;
}