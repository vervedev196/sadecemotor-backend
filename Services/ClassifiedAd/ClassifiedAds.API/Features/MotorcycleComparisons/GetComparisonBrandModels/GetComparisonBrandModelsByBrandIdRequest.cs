using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetComparisonBrandModels;

public class GetComparisonBrandModelsByBrandIdRequest(Guid brandId) : IRequest<Response<List<GetComparisonBrandModelsByBrandIdResponse>>>
{
    public Guid BrandId { get;} = brandId;
}