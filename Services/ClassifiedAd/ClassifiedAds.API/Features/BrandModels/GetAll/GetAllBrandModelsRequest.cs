using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.BrandModels.GetAll;

public class GetAllBrandModelsRequest(Guid brandId, bool onlyListingBrands = false) : IRequest<Response<List<GetAllBrandModelsResponse>>>
{
    public Guid BrandId { get;} = brandId;
    public bool OnlyListingBrandModels { get; } = onlyListingBrands;
}