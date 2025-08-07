using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Brands.GetById;

public class GetBrandByIdRequest(Guid brandId) : IRequest<Response<GetBrandByIdResponse>>
{
    public Guid BrandId { get; } = brandId;
}