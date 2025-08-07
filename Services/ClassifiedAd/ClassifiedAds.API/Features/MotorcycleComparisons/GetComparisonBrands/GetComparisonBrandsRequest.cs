using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetComparisonBrands;

public class GetComparisonBrandsRequest() : IRequest<Response<List<GetComparisonBrandsResponse>>>
{
}