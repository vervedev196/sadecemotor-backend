using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using MediatR;

namespace ClassifiedAds.API.Features.FeedElasticsearchData.FeedFilterSlugs;

public class FeedElasticsearchFilterSlugDataRequestHandler(
    IElasticFilterSlugRepository elasticFilterSlugRepository,
    ICategoryRepository categoryRepository) : IRequestHandler<FeedElasticsearchFilterSlugDataRequest>
{
    public Task Handle(FeedElasticsearchFilterSlugDataRequest request, CancellationToken cancellationToken)
    {
        var getAllCategoriesSpecification = new GetAllParentCategoriesSpecification("Brands", "Brands.Models",
            "ChildCategories", "ChildCategories.Brands", "ChildCategories.Brands.Models");
        var categories = categoryRepository.GetAll(getAllCategoriesSpecification).ToList();

        List<FilterSlug> filterSlugs = [];

        foreach (var mainCategory in categories)
        {
            var categorySlug = new FilterSlug
            {
                CategoryId = mainCategory.CategoryId,
                Slug = mainCategory.Slug,
                Id = mainCategory.Slug
            };
            elasticFilterSlugRepository.Update(categorySlug);

            foreach (var brand in mainCategory.Brands)
            {
                var brandSlug = new FilterSlug
                {
                    CategoryId = brand.CategoryId,
                    Slug = $"{brand.Slug}-{brand.Category.Slug}",
                    Id = $"{brand.Slug}-{brand.Category.Slug}",
                    BrandId = brand.BrandId
                };
                elasticFilterSlugRepository.Update(brandSlug);

                foreach (var model in brand.Models)
                {
                    var modelSlug = new FilterSlug
                    {
                        CategoryId = brand.CategoryId,
                        Slug = $"{brand.Slug}-{model.Slug}-{mainCategory.Slug}",
                        Id = $"{brand.Slug}-{model.Slug}-{mainCategory.Slug}",
                        BrandId = brand.BrandId,
                        BrandModelId = model.BrandModelId
                    };
                    elasticFilterSlugRepository.Update(modelSlug);
                }
            }

            foreach (var childCategory in mainCategory.ChildCategories)
            {
                var childCategorySlug = new FilterSlug
                {
                    CategoryId = childCategory.CategoryId,
                    Slug = childCategory.Slug,
                    Id = childCategory.Slug
                };
                elasticFilterSlugRepository.Update(childCategorySlug);

                foreach (var brand in childCategory.Brands)
                {
                    var brandSlug = new FilterSlug
                    {
                        CategoryId = brand.CategoryId,
                        Slug = $"{brand.Slug}-{childCategory.Slug}",
                        Id = $"{brand.Slug}-{childCategory.Slug}",
                        BrandId = brand.BrandId
                    };
                    elasticFilterSlugRepository.Update(brandSlug);
                }
            }
        }

        return Task.CompletedTask;
    }
}