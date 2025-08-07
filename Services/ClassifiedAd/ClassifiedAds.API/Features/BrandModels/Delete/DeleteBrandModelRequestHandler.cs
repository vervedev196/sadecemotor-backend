using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MediatR;

namespace ClassifiedAds.API.Features.BrandModels.Delete;

public class DeleteBrandModelRequestHandler(
    IBrandModelRepository brandModelRepository,
    IClassifiedAdRepository classifiedAdRepository) : IRequestHandler<DeleteBrandModelRequest>
{
    public async Task Handle(DeleteBrandModelRequest request, CancellationToken cancellationToken)
    {
        var brandModelSpecification = new GetBrandModelByIdSpecification(request.Id);
        var brandModel = brandModelRepository.Get(brandModelSpecification);

        if (brandModel == null)
        {
            throw new BrandModelNotFoundException(ErrorMessages.BrandModelNotFound);
        }

        var getClassifiedAdByBrandModelId = new GetClassifiedAdByBrandModelIdSpecification(request.Id);
        var anyClassifiedAd = classifiedAdRepository.Any(getClassifiedAdByBrandModelId);

        if (anyClassifiedAd)
        {
            throw new BrandModelRelatedToClassifiedAdException(ErrorMessages.BrandModelRelatedToClassifiedAdd);
        }
        
        brandModel.Delete(request.DeletedBy);
        brandModelRepository.Update(brandModel);

        await brandModelRepository.SaveAsync(cancellationToken);
    }
}