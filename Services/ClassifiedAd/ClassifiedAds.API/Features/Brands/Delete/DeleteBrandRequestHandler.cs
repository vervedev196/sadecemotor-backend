using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using MediatR;

namespace ClassifiedAds.API.Features.Brands.Delete;

public class DeleteBrandRequestHandler(IBrandRepository brandRepository, IBrandModelRepository brandModelRepository) : IRequestHandler<DeleteBrandRequest>
{
    public async Task Handle(DeleteBrandRequest request, CancellationToken cancellationToken)
    {
        var brandSpecification = new GetBrandByIdSpecification(request.Id);
        var brand = brandRepository.Get(brandSpecification);

        if (brand == null)
        {
            throw new BrandNotFoundException(ErrorMessages.BrandNotFound);
        }

        var hasModel = new GetBrandModelsByBrandIdSpecification(request.Id);
        var modelExist = brandModelRepository.Any(hasModel);

        if (modelExist)
        {
            throw new BrandHasModelsCanNotDeleteException(ErrorMessages.BrandHasModelDeleteException);
        }

        brand.Delete(request.DeletedBy);

        brandRepository.Update(brand);
        await brandRepository.SaveAsync(cancellationToken);
    }
}