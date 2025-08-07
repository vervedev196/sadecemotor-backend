using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.BrandModels.GetById;

public class GetBrandModelByIdRequest(Guid brandModelId) : IRequest<Response<GetBrandModelByIdResponse>>
{
    public Guid BrandModelId { get; } = brandModelId;
}