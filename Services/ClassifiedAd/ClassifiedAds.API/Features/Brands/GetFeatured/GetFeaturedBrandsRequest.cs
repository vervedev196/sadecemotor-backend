using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Brands.GetFeatured;

public class GetFeaturedBrandsRequest(Guid categoryId) : IRequest<Response<List<GetFeaturedBrandsResponse>>>, ICacheableRequest
{
    public Guid CategoryId { get; } = categoryId;
    public bool Bypassed { get; } = false;
    public string Key { get; } = $"FeaturedBrands:{categoryId}";
    public TimeSpan? Expiration { get; set; }
    public TimeSpan? AbsoluteExpirationRelativeToNow { get; } = TimeSpan.FromHours(1);
}