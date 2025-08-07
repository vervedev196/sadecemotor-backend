using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandPools;
using MediatR;

namespace ClassifiedAds.API.Features.BrandPools.Update;

public class UpdateBrandPoolRequestHandler(IBrandPoolRepository brandPoolRepository) : IRequestHandler<UpdateBrandPoolRequest>
{
    public async Task Handle(UpdateBrandPoolRequest request, CancellationToken cancellationToken)
    {
        var specification = new GetBrandPoolByIdSpecification(request.Id);
        var brandPool = brandPoolRepository.Get(specification);
        
        if (brandPool == null)
        {
            throw new BrandPoolNotFoundException(ErrorMessages.BrandPoolNotFound);
        }

        brandPool.Update(request.Name);
        brandPoolRepository.Update(brandPool);

        await brandPoolRepository.SaveAsync(cancellationToken);
    }
}