using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandPools;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MediatR;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.BrandPools.Approve;

public class ApproveBrandPoolRequestHandler(IBrandPoolRepository brandPoolRepository, IBrandRepository brandRepository, IClassifiedAdRepository classifiedAdRepository) : IRequestHandler<ApproveBrandPoolRequest>
{
    public async Task Handle(ApproveBrandPoolRequest request, CancellationToken cancellationToken)
    {
        var brandPoolSpecification = new GetBrandPoolByIdSpecification(request.BrandPoolId);
        var brandPool = brandPoolRepository.Get(brandPoolSpecification);

        if (brandPool == null)
        {
            throw new BrandPoolNotFoundException(ErrorMessages.BrandPoolNotFound);
        }
        
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(brandPool.ClassifiedAdId);
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }
        
        brandPool.Approve(request.ApprovedBy);
        
        var brand = new Brand(classifiedAd.CategoryId, brandPool.Name, string.Empty, null, request.ApprovedBy, brandPool.Name.GenerateSlug());
        brandRepository.Add(brand);
        
        classifiedAd.ChangeBrand(brand.BrandId, request.ApprovedBy);
        classifiedAdRepository.Update(classifiedAd);
        
        brandPoolRepository.Update(brandPool);
        await brandPoolRepository.SaveAsync(cancellationToken);
    }
}