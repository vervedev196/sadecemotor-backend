using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Brands.GetByCategoryId;

public class GetBrandsByCategoryIdRequest(Guid categoryId, bool onlyListingBrands) : IRequest<Response<List<GetBrandsByCategoryIdResponse>>>
{
    public Guid CategoryId { get; } = categoryId;
    public bool OnlyListingBrands { get; } = onlyListingBrands;
}