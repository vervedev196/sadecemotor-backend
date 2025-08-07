using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using MediatR;
using Nest;
using SadeceMotor.Shared.Contracts.ClassifiedAd.Search;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetBySearchTerm;

public class GetClassifiedAdsBySearchTermRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    ICategoryRepository categoryRepository,
    IElasticClassifiedAdRepository elasticClassifiedAdRepository,
    IStorage storage,
    IBus bus)
    : IRequestHandler<GetClassifiedAdsBySearchTermRequest, SadeceMotor.Shared.Models.Response<List<GetClassifiedAdsBySearchTermResponse>>>
{
    public async Task<SadeceMotor.Shared.Models.Response<List<GetClassifiedAdsBySearchTermResponse>>> Handle(
        GetClassifiedAdsBySearchTermRequest request, CancellationToken cancellationToken)
    {
        var response = new List<GetClassifiedAdsBySearchTermResponse>();
        /*
        var classifiedAdSpecification = new GetClassifiedAdBySearchTermSpecification(request.SearchTerm, "Category");
        var classifiedAds = classifiedAdRepository.GetAll(classifiedAdSpecification);

        var mainCategorySpecification = new GetAllParentCategoriesSpecification();
        var mainCategories = categoryRepository.GetAll(mainCategorySpecification).ToList();

        foreach (var category in mainCategories)
        {
            response.Add(new GetClassifiedAdsBySearchTermResponse()
            {
                CategoryType = category.CategoryType,
                CategoryId = category.CategoryId,
                Count = classifiedAds.Count(w => w.Category.CategoryType == category.CategoryType),
                CategoryImageUrl = category.ImageUrl != null ? category.ImageUrl.ToAbsoluteUrl() : "",
                Items = classifiedAds.Where(w => w.Category.CategoryType == category.CategoryType).Select(s => new GetClassifiedAdsBySearchTermResponseItem()
                {
                    Count = 1,
                    Filter = $"{s.Slug}-{s.ClassifiedAdNumber}",
                    Slug = $"{s.Slug}-{s.ClassifiedAdNumber}",
                    Text = s.Title,
                    ClassifiedAdNumber = s.ClassifiedAdNumber
                }).Take(5).ToList()
            });
        }*/
        
        bus.Publish(new ClassifiedAdsSearchedEvent(request.SearchTerm, request.AccountId), cancellationToken);
        
        var mainCategorySpecification = new GetAllParentCategoriesSpecification();
        var mainCategories = categoryRepository.GetAll(mainCategorySpecification).ToList();

        var result = await elasticClassifiedAdRepository.SearchBasic(request.SearchTerm, cancellationToken);

        var categoryResponse = mainCategories.Select(s => new GetClassifiedAdsBySearchTermResponse()
        {
            CategoryType = s.CategoryType,
            CategoryId = s.CategoryId,
            Count = 0,
            CategoryImageUrl = s.ImageUrl != null ? s.ImageUrl.ToAbsoluteUrl() : "",
            Items = new()
        }).ToList();

        var motorcycleCategory = categoryResponse.Find(w => w.CategoryType == CategoryType.Motorcycle);

        if (result.Aggregations.Count == 0) return new SadeceMotor.Shared.Models.Response<List<GetClassifiedAdsBySearchTermResponse>>(response);

        var aggregationResult = result.Aggregations.Terms("category");

        foreach (var bucket in aggregationResult.Buckets)
        {
            var esClassifiedAds = bucket.TopHits("top_hits").Documents<ClassifiedAd>();

            var category =
                categoryResponse.FirstOrDefault(w => ((int)w.CategoryType).ToString() == bucket.Key);
            category.Count = (int)bucket.DocCount;

            var titleMatch = 0;
            foreach (var esClassifiedAd in esClassifiedAds)
            {
                
                category.Items.Add(new GetClassifiedAdsBySearchTermResponseItem()
                {
                    Count = null, //(int)bucket.DocCount,
                    //Filter = new GetClassifiedAdsBySearchTermResponseFiltersQuery() { CategoryType = category.CategoryType, BrandIds = [esClassifiedAd.Brand.Id] },
                    Text = esClassifiedAd.Title,
                    ClassifiedAdNumber = esClassifiedAd.ClassifiedAdNumber,
                    Filter = $"{esClassifiedAd.Slug}",
                    Slug = $"{esClassifiedAd.Slug}",
                });
                if (esClassifiedAd.Title.ToLowerInvariant().Contains(request.SearchTerm.ToLowerInvariant(),StringComparison.InvariantCulture))
                {
                    titleMatch++;
                }
            }
            category.Order = titleMatch;
        }

        categoryResponse = categoryResponse.OrderByDescending(cr => cr.Order).Select((s,index) =>
        {
            s.Order = index;
            return s;
        }).ToList();
        
        response.AddRange(categoryResponse);
        return new SadeceMotor.Shared.Models.Response<List<GetClassifiedAdsBySearchTermResponse>>(response);
    }
}

/*
 * var motorcycleCategory = categoryResponse.Find(w => w.CategoryType == CategoryType.Motorcycle);
   var motorcycleFilter = result.Aggregations.Filter("motorcycle");
   motorcycleCategory.Count = (int)motorcycleFilter.DocCount;
   var motorcycleBrands = motorcycleFilter.Terms("brand");
   foreach (var bucket in motorcycleBrands.Buckets)
   {
       var esClassifiedAd = bucket.TopHits("brand_top_hits").Documents<ClassifiedAd>().FirstOrDefault();

       motorcycleCategory.Items.Add(new GetClassifiedAdsBySearchTermResponseItem()
       {
           Count = (int)bucket.DocCount,
           Filter = new GetClassifiedAdsBySearchTermResponseFiltersQuery(){ CategoryType = motorcycleCategory.CategoryType, CategoryIds = [esClassifiedAd.Category.Id] },
           Text = esClassifiedAd.Brand.Name,
           ClassifiedAdNumber = esClassifiedAd.ClassifiedAdNumber,
           Slug = $"{esClassifiedAd.Brand.Slug}-{esClassifiedAd.Category.Slug}"
       });
   }

   var categoryFilter = result.Aggregations.Filter("other");

   var categoryTerms = categoryFilter.Terms("category");

   foreach (var bucket in categoryTerms.Buckets)
   {
       var esClassifiedAd = bucket.TopHits("top_hits").Documents<ClassifiedAd>().FirstOrDefault();

       var category = categoryResponse.FirstOrDefault(w => (int)w.CategoryType == (int)esClassifiedAd.Category.CategoryType);
       category.Count = (int)bucket.DocCount;
       category.Items.Add(new GetClassifiedAdsBySearchTermResponseItem()
       {
           Count = (int)bucket.DocCount,
           Filter = new GetClassifiedAdsBySearchTermResponseFiltersQuery(){ CategoryType = category.CategoryType, BrandIds = [esClassifiedAd.Brand.Id] },
           Text = esClassifiedAd.Brand.Name,
           ClassifiedAdNumber = esClassifiedAd.ClassifiedAdNumber,
           Slug = $"{esClassifiedAd.Brand.Slug}-{esClassifiedAd.Category.Slug}"
       });
   }

   response.AddRange(categoryResponse);
 */