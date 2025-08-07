using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.Brands.Update;

public class UpdateBrandRequestHandler(IBrandRepository brandRepository, IElasticFilterSlugRepository elasticFilterSlugRepository, IStorage storage) : IRequestHandler<UpdateBrandRequest>
{
    public async Task Handle(UpdateBrandRequest request, CancellationToken cancellationToken)
    {
        var brandSpecification = new GetBrandByIdSpecification(request.BrandId, "Category");
        var brand = brandRepository.Get(brandSpecification);

        if (brand == null)
        {
            throw new BrandNotFoundException(ErrorMessages.BrandNotFound);
        }

        if(request.Image != null)
        {
            var imageUrl = request.Image != null
                ? await storage.UploadFileAsync("classifieds-service/brand", request.Name.GenerateSlug(), request.Image)
                : "";
            brand.Update(request.Name, request.Slug, imageUrl, request.FeaturedOrder, request.ModifiedBy);
        }
        else
        {
            brand.UpdateName(request.Name, request.Slug, request.FeaturedOrder, request.ModifiedBy);
        }
        
        brandRepository.Update(brand);
        await brandRepository.SaveAsync(cancellationToken);

        var brandSlug = new FilterSlug
        {
            CategoryId = brand.CategoryId,
            Slug = $"{brand.Slug}-{brand.Category.Slug}",
            Id = $"{brand.Slug}-{brand.Category.Slug}",
            BrandId = brand.BrandId
        };
        elasticFilterSlugRepository.Update(brandSlug);
    }
}