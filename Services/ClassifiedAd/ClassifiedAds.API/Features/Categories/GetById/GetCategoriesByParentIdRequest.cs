using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Categories.GetById;

public class GetCategoriesByParentIdRequest(Guid id) : IRequest<Response<List<GetCategoriesByParentIdResponse>>>, ICacheableRequest
{
    public Guid Id { get; } = id;
    public bool Bypassed { get; } = false;
    public string Key { get; } = $"categories:{id}";
    public TimeSpan? Expiration { get; set; }
    public TimeSpan? AbsoluteExpirationRelativeToNow { get; }
}