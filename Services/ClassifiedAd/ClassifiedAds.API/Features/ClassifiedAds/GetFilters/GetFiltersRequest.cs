using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds.Models;
using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetFilters;

public class GetFiltersRequest(Guid categoryId) : GetClassifiedAdsFilterModel, IRequest<Response<List<GetFiltersResponse>>>, ICacheableRequest
{
    public Guid CategoryId { get; set; } = categoryId;
    public bool Bypassed { get; } = false;
    public string Key { get; } = $"GetFiltersRequest:{categoryId}";
    public TimeSpan? Expiration { get; set; }
    public TimeSpan? AbsoluteExpirationRelativeToNow { get; } = TimeSpan.FromHours(1);
}