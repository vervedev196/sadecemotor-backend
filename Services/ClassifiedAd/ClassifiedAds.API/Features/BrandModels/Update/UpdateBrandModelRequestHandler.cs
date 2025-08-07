using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.BrandModels.Update;

public class UpdateBrandModelRequestHandler(IBrandModelRepository brandModelRepository, IElasticFilterSlugRepository elasticFilterSlugRepository, IStorage storage) : IRequestHandler<UpdateBrandModelRequest>
{
    public async Task Handle(UpdateBrandModelRequest request, CancellationToken cancellationToken)
    {
        var brandModelSpecification = new GetBrandModelByIdSpecification(request.BranModelId, "Brand.Category");
        var brandModel = brandModelRepository.Get(brandModelSpecification);

        if (brandModel == null)
        {
            throw new BrandModelNotFoundException(ErrorMessages.BrandModelNotFound);
        }

        if (request.Image != null)
        {
            var imageUrl = await storage.UploadFileAsync("classifieds-service/brand", request.Name.GenerateSlug(), request.Image);
            brandModel.UpdateImageUrl(imageUrl, request.ModifiedBy);
        }
        
        brandModel.Update(request.Name, request.Slug, request.ModifiedBy);
        brandModelRepository.Update(brandModel);
        
        await brandModelRepository.SaveAsync(cancellationToken);
        
        var brandSlug = new FilterSlug
        {
            CategoryId = brandModel.Brand.CategoryId,
            Slug = $"{brandModel.Brand.Slug}-{brandModel.Brand.Category.Slug}",
            Id = $"{brandModel.Brand.Slug}-{brandModel.Brand.Category.Slug}",
            BrandId = brandModel.Brand.BrandId
        };
        elasticFilterSlugRepository.Update(brandSlug);
    }
}