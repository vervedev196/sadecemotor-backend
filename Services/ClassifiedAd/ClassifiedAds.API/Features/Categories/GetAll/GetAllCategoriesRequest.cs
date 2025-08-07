using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Categories.GetAll;

public class GetAllCategoriesRequest : IRequest<Response<List<GetAllCategoriesResponse>>>, ICacheableRequest
{
    public bool Bypassed { get; } = false;
    public string Key { get; } = "categories";
    public TimeSpan? Expiration { get; set; }
    public TimeSpan? AbsoluteExpirationRelativeToNow { get; }
}