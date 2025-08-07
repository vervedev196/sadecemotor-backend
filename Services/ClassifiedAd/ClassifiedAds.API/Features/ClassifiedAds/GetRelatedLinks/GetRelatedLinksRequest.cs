using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetRelatedLinks;

public class GetRelatedLinksRequest(Guid categoryId, Guid brandId, Guid? brandModelId) : IRequest<Response<GetRelatedLinksResponse>>
{
    public Guid CategoryId { get; } = categoryId;
    public Guid? BrandModelId { get; } = brandModelId;
    public Guid BrandId { get; } = brandId;
}