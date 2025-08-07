using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using MediatR;

namespace ClassifiedAds.API.Features.Brands.UpdateFeaturedOrder;

public class UpdateFeaturedOrderBrandRequestHandler(IBrandRepository brandRepository)
    : IRequestHandler<UpdateFeaturedOrderBrandRequest>
{
    public async Task Handle(UpdateFeaturedOrderBrandRequest request, CancellationToken cancellationToken)
    {
        var brandSpecification = new GetBrandByIdSpecification(request.BrandId);
        var brand = brandRepository.Get(brandSpecification);

        if (brand == null)
        {
            throw new BrandNotFoundException(ErrorMessages.BrandNotFound);
        }

        brand.SetFeaturedOrder(request.FeaturedOrder, request.ModifiedBy);

        brandRepository.Update(brand);
        await brandRepository.SaveAsync(cancellationToken);
    }
}