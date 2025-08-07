using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.VehicleTypes;
using LinqKit;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Nest;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Brand = ClassifiedAds.Data.Relational.Entities.Brand;
using Category = ClassifiedAds.Data.Relational.Entities.Category;
using City = ClassifiedAds.Data.Relational.Entities.City;
using ClassifiedAd = ClassifiedAds.Data.Relational.Entities.ClassifiedAd;
using VehicleType = ClassifiedAds.Data.Relational.Entities.VehicleType;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetClassifiedAds;

public class GetFilteredClassifiedAdsRequestHandler(
    IMemoryCache memoryCache,
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IBrandRepository brandRepository,
    IVehicleTypeRepository vehicleTypeRepository,
    ICityRepository cityRepository,
    ICategoryRepository categoryRepository,
    IMetadataFormRepository metadataFormRepository,
    IMapper mapper,
    IElasticClassifiedAdRepository elasticClassifiedAdRepository,
    IElasticFilterSlugRepository elasticFilterSlugRepository,
    IBus bus)
    : IRequestHandler<GetClassifiedAdsRequest,
        PagedResponse<ClassifiedAdsResponse, FiltersResponse>>
{
    public async Task<PagedResponse<ClassifiedAdsResponse, FiltersResponse>> Handle(GetClassifiedAdsRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Filter.FilterSlug != null)
        {
            await GetFilterDataBySlug(request);
        }

        var pageIndex = request.PageIndex - 1;
        const int maxAcceleratedClassifieds = 6;
        var shouldNoFilter = request.Filter is
        {
            BrandIds: null or [],
            CityIds: null or [],
            BrandModelIds: null or [],
            MetadataFilters: null or [],
            MaxPrice: null,
            MinPrice: null,
            VehicleTypeIds: null or [],
            TownIds: null,
            SearchTerm: null
        };

        var originalPageSize = request.PageSize;
        var pageSize = request.PageSize;
        List<ClassifiedAdsResponse> acceleratedClassifieds = [];

        var acceleratePlaceType = shouldNoFilter ? ElasticAcceleratePlace.ShowInCategoryPage : ElasticAcceleratePlace.ShowAtTop;
        var acceleratedClassifiedsResponse =
            await elasticClassifiedAdRepository.GetAcceleratedClassifiedAdsByDate(DateTime.UtcNow, acceleratePlaceType, request.Filter, pageIndex, maxAcceleratedClassifieds, cancellationToken);
        pageSize -= acceleratedClassifiedsResponse.Documents.Count;
        if (acceleratedClassifiedsResponse.Documents.Count != 0)
        {
            acceleratedClassifieds = mapper.Map<List<ClassifiedAdsResponse>>(acceleratedClassifiedsResponse.Documents);
        }

        var acceleratePageCount = acceleratedClassifiedsResponse.Total / maxAcceleratedClassifieds;
        var accelerateLastPageAdCount = acceleratedClassifiedsResponse.Total % maxAcceleratedClassifieds;

        int passedAcceleratedClassifiedsCount = 0;
        if (acceleratePageCount >= pageIndex + 1)
        {
            passedAcceleratedClassifiedsCount = (pageIndex + 1) * maxAcceleratedClassifieds;
        }
        else if (acceleratePageCount == pageIndex)
        {
            passedAcceleratedClassifiedsCount = maxAcceleratedClassifieds * pageIndex;
        }
        else
        {
            passedAcceleratedClassifiedsCount = (int)acceleratedClassifiedsResponse.Total;
        }

        var ids = acceleratedClassifieds.Select(s => s.Id).ToList();
        var from = pageIndex == 0 ? 0 : pageIndex * originalPageSize - passedAcceleratedClassifiedsCount;
        var result = await elasticClassifiedAdRepository.Filter(request.Filter, from, pageSize, acceleratePlaceType, ids);
        result.Documents.ForEach(f => f.AcceleratePackages = f.AcceleratePackages.Where(s => s.AcceleratePlace == ElasticAcceleratePlace.MakeDifferent).ToList());
        var classifiedAdData = mapper.Map<List<ClassifiedAdsResponse>>(result.Documents);

        var count = (result.Total < 0 ? 0 : result.Total);

        var filters = PrepareFilters(request, result);

        if (acceleratedClassifieds?.Count != 0)
        {
            var acceleratedClassifiedIds = acceleratedClassifieds.Select(p => p.Id).ToList();
            var isBrandView = !request.Filter.CategoryType.HasValue;
            var isCategoryView = request.Filter.CategoryType.HasValue;
            await bus.Publish(new ClassifiedAdListViewedEvent(acceleratedClassifiedIds, isBrandView, isCategoryView), cancellationToken);
        }

        if (classifiedAdData?.Count != 0)
        {
            acceleratedClassifieds.AddRange(classifiedAdData);
        }

        var response = new PagedResponse<ClassifiedAdsResponse, FiltersResponse>(acceleratedClassifieds, filters, (int)count, request.PageIndex, request.PageSize);
        if (response.TotalPages < response.PageIndex) response.Data = [];
        return response;
    }

    private async Task GetFilterDataBySlug(GetClassifiedAdsRequest request)
    {
        var filterSlugDataResponse = await elasticFilterSlugRepository.GetBySlug(request.Filter.FilterSlug!);

        if (!filterSlugDataResponse.IsValid)
        {
            throw new FilterSlugDataResponseNotValidException(ErrorMessages.FilterSlugDataResponseNotValid);
        }

        if (filterSlugDataResponse.Documents.Count > 0)
        {
            var filterSlugData = filterSlugDataResponse.Documents.First();

            if (filterSlugData.BrandModelId.HasValue)
            {
                if (request.Filter.BrandModelIds == null)
                    request.Filter.BrandModelIds = [filterSlugData.BrandModelId.Value];
                else
                    request.Filter.BrandModelIds.Add(filterSlugData.BrandModelId.Value);
            }

            if (filterSlugData.BrandId.HasValue)
            {
                if (request.Filter.BrandIds == null)
                    request.Filter.BrandIds = [filterSlugData.BrandId.Value];
                else
                    request.Filter.BrandIds.Add(filterSlugData.BrandId.Value);
            }

            request.Filter.CategoryId = filterSlugData.CategoryId;
        }
    }

    private FiltersResponse PrepareFilters(GetClassifiedAdsRequest request, ISearchResponse<Data.ElasticSearch.Entities.ClassifiedAd> searchResponse)
    {
        if (request.Filter.MetadataFilters is { Count: > 0 })
        {
            request.Filter.MetadataFilters = request.Filter.MetadataFilters.Where(w =>
                w.NumericMaxValue != null || w.NumericMinValue != null || w.MetadataValueIds?.Count > 0 ||
                (w.MetadataTypeId != null && (request.Filter.VehicleTypeIds?.Contains(w.MetadataTypeId!.Value) ?? false))).ToList();
        }

        var filter = new FiltersResponse
        {
            FilterRequestObject = request.Filter
        };

        var category = PrepareCategoryFilterData(searchResponse, request, filter);
        PrepareVehicleTypeFilterData(searchResponse, filter);
        PrepareCityTownFilterData(searchResponse, filter);
        PrepareBrandAndModelsFilterData(searchResponse, filter, category, request);

        filter.Price = new FiltersPriceModel()
            { MinPrice = new Money(0), MaxPrice = new Money(100_000_000) };

        filter.Metadata = PrepareMetadata(category.CategoryId, searchResponse, filter);

        return filter;
    }

    private Category PrepareCategoryFilterData(ISearchResponse<Data.ElasticSearch.Entities.ClassifiedAd> searchResponse,
        GetClassifiedAdsRequest request, FiltersResponse filter)
    {
        List<Category> categories = [];
        Category category;
        if (request.Filter.CategoryId.HasValue || request.Filter.CategoryType != null)
        {
            category = CheckCategoryId(request.Filter.CategoryId, request.Filter.CategoryType);
            request.Filter.CategoryType = category.CategoryType;
            request.Filter.CategoryId = category.CategoryId;
        }
        else
            throw new CategoryNotFoundException(ErrorMessages.CategoryNotFound);

        categories = GetAllCategories(request.Filter.CategoryType);
        var classifiedAdCategoryIds =
            searchResponse.Aggregations.Terms("category")?.Buckets.Select(s => s.Key).ToList();
        if (classifiedAdCategoryIds != null)
        {
            categories = categories.Where(w => classifiedAdCategoryIds.Contains(w.CategoryId.ToString()) || (request.Filter.CategoryId == w.CategoryId)).ToList();
        }

        filter.Categories = mapper.Map<List<FilterCategoryModel>>(categories);

        return category;
    }

    private void PrepareVehicleTypeFilterData(ISearchResponse<Data.ElasticSearch.Entities.ClassifiedAd> searchResponse,
        FiltersResponse filter)
    {
        if (filter.FilterRequestObject.CategoryType != CategoryType.Motorcycle)
            return;

        var vehicleTypes = GetAllVehicleTypes();
        var vehicleTypeCounts = searchResponse.Aggregations.Terms("vehicleType")?.Buckets ?? null;
        filter.VehicleTypes = vehicleTypes.Select(s => new FiltersValueCountModel
        {
            Id = s.VehicleTypeId,
            Value = s.Name,
            DataCount = vehicleTypeCounts != null
                ? (int)(vehicleTypeCounts.FirstOrDefault(f => f.Key == s.VehicleTypeId.ToString())?.DocCount ?? 0)
                : 0,
            Slug = s.Name.GenerateSlug(),
            LastListingDate = s.LastClassifiedAdDate
        }).Where(w => w.DataCount > 0 || (filter.FilterRequestObject.VehicleTypeIds?.Contains(w.Id) ?? false)).OrderBy(o => o.Value).ToList();
    }

    private void PrepareCityTownFilterData(ISearchResponse<Data.ElasticSearch.Entities.ClassifiedAd> searchResponse,
        FiltersResponse filter)
    {
        var cities = GetAllCities();
        var cityCounts = searchResponse.Aggregations.Terms("city")?.Buckets;
        var townCounts = searchResponse.Aggregations.Terms("town")?.Buckets;
        filter.Cities = cities.Select(s => new FiltersCityModel
        {
            Id = s.CityId,
            Value = s.Name,
            SubValues = s.Towns.Select(st => new FiltersValueCountModel
            {
                Id = st.TownId,
                Value = st.Name,
                DataCount = townCounts != null
                    ? (int)(townCounts.FirstOrDefault(f => f.Key == st.TownId.ToString())?.DocCount ?? 0)
                    : 0,
                Slug = st.Slug,
                LastListingDate = st.LastClassifiedAdDate
            }).Where(w => w.DataCount > 0).OrderBy(o => o.Value).ToList(),
            DataCount = cityCounts != null
                ? (int)(cityCounts.FirstOrDefault(f => f.Key == s.CityId.ToString())?.DocCount ?? 0)
                : 0,
            Slug = s.Slug,
            LastListingDate = s.LastClassifiedAdDate
        }).Where(w => w.DataCount > 0 || (filter.FilterRequestObject.CityIds?.Contains(w.Id) ?? false)).OrderBy(o => o.Value).ToList();
    }

    private void PrepareBrandAndModelsFilterData(
        ISearchResponse<Data.ElasticSearch.Entities.ClassifiedAd> searchResponse, FiltersResponse filter,
        Category category, GetClassifiedAdsRequest request)
    {
        if (category.CategoryType != CategoryType.Motorcycle && category.ParentCategoryId == null)
            return;

        var brands = GetBrandsByCategoryId(category.CategoryId);
        var brandCounts = searchResponse.Aggregations.Terms("brand")?.Buckets;
        var brandModelCounts = searchResponse.Aggregations.Terms("model")?.Buckets;
        filter.Brands = brands.Select(s => new FiltersBrandModel
            {
                Id = s.BrandId,
                Value = s.Name,
                Slug = $"{s.Slug}-{category.Slug}",
                LastListingDate = s.LastClassifiedAdDate,
                SubValues = s.Models.Select(st => new FiltersValueCountModel
                    {
                        Id = st.BrandModelId,
                        Value = st.Name,
                        DataCount = brandModelCounts != null
                            ? (int)(brandModelCounts.FirstOrDefault(f => f.Key == st.BrandModelId.ToString())
                                        ?.DocCount ??
                                    0)
                            : 0,
                        Slug = $"{s.Slug}-{st.Slug}-{category.Slug}",
                        LastListingDate = s.LastClassifiedAdDate
                    }).Where(w => w.DataCount > 0 || (request.Filter.BrandModelIds?.Contains(w.Id) ?? false))
                    .OrderBy(o => o.Value).ToList(),
                DataCount = brandCounts != null
                    ? (int)(brandCounts.FirstOrDefault(f => f.Key == s.BrandId.ToString())?.DocCount ?? 0)
                    : 0
            }).Where(w => w.DataCount > 0 || (request.Filter.BrandIds?.Contains(w.Id) ?? false)).OrderBy(o => o.Value)
            .ToList();
    }

    private List<FiltersMeta> PrepareMetadata(Guid? categoryId,
        ISearchResponse<Data.ElasticSearch.Entities.ClassifiedAd> searchResponse, FiltersResponse filter)
    {
        var metadataTypes = GetMetadataForms(categoryId.Value);
        var mappedMetadata = mapper.Map<List<FiltersMeta>>(metadataTypes);

        var metadataValueData = searchResponse.Aggregations.Nested("metadata") != null ? searchResponse.Aggregations.Nested("metadata").Values.FirstOrDefault() : null;

        if (metadataValueData == null)
            return mappedMetadata;

        if (metadataValueData is not BucketAggregate metadataValues)
            return mappedMetadata;

        var keys = metadataValues.Items.Where(w => w != null).Select(s => s as KeyedBucket<object>).ToList()
            .Select(s => Guid.Parse(s.Key.ToString())).ToList();

        var selectedIds = filter.FilterRequestObject.MetadataFilters?.Where(w => w.MetadataValueIds != null).SelectMany(s => s.MetadataValueIds).Select(s => s.Value).ToList();

        if (selectedIds != null)
            keys.AddRange(selectedIds);

        foreach (var metadata in mappedMetadata)
        {
            metadata.Values = metadata.Values.Where(w => keys.Contains(w.Id)).ToList();
        }

        return mappedMetadata;
    }

    private Category CheckCategoryId(Guid? categoryId, CategoryType? categoryType)
    {
        Category? category;
        if (categoryId != null)
        {
            category = GetCategoryById(categoryId.Value);
        }
        else if (categoryType != null)
        {
            category = GetCategoryByType(categoryType.Value);
        }
        else
        {
            throw new CategoryNotFoundException(ErrorMessages.CategoryNotFound);
        }


        return category;
    }

    private List<ClassifiedAdsResponse> PrepareClassifiedAds(GetClassifiedAdsRequest request, out int pageSize,
        out int pageIndex,
        out int skipCount, out int count)
    {
        var classifiedAdData = new List<ClassifiedAd>();
        pageSize = request.PageSize;
        pageIndex = request.PageIndex > 0 ? request.PageIndex - 1 : 0;
        skipCount = 0;
        AcceleratePlace acceleratePlace = request.Filter.BrandIds != null && request.Filter.BrandIds.Count > 0
            ? AcceleratePlace.ShowInCategoryPage
            : AcceleratePlace.ShowAtTop;

        var metadataTypeConfigs = GetMetadataTypeConfigs();
        var showInListMetadataTypeIds =
            metadataTypeConfigs.OrderBy(o => o.Order).Select(s => s.MetadataTypeId).ToList();

        var acceleratedClassifieds =
            GetAcceleratedClassifieds(request, showInListMetadataTypeIds, pageIndex, pageSize, acceleratePlace);

        if (acceleratedClassifieds.Any())
        {
            classifiedAdData.AddRange(acceleratedClassifieds);
            pageSize -= classifiedAdData.Count;
        }
        else if (pageIndex > 0)
        {
            var acceleratedClassifiedsCount = GetClassifiedsCount(request, acceleratePlace);
            if (acceleratedClassifiedsCount > 0)
            {
                skipCount = (pageSize * pageIndex) - acceleratedClassifiedsCount;
            }
        }

        if (pageSize > 0)
        {
            var classifiedAds = GetClassifiedAds(request, showInListMetadataTypeIds, pageIndex, pageSize, skipCount,
                acceleratePlace);

            if (classifiedAds.Any())
            {
                classifiedAdData.AddRange(classifiedAds);
            }
        }

        count = GetClassifiedsCount(request, null);

        return mapper.Map<List<ClassifiedAdsResponse>>(classifiedAdData);
    }

    private List<ClassifiedAd> GetClassifiedAds(GetClassifiedAdsRequest request, List<Guid> showInListMetadataTypeIds,
        int pageIndex, int pageSize,
        int skipCount, AcceleratePlace acceleratePlace)
    {
        var classifiedAdFilterSpecification = new GetClassifiedAdsByFilterValuesSpecification(request.Filter,
            showInListMetadataTypeIds, pageIndex,
            pageSize, skipCount, acceleratePlace, false, "City",
            "Metadata.Type", "Metadata.Type.MetadataTypeConfig",
            "Metadata.Value",
            "Media", "AdAcceleratePackages");
        var classifiedAds = classifiedAdRepository.GetAll(classifiedAdFilterSpecification).ToList();
        return classifiedAds;
    }

    private List<ClassifiedAd> GetAcceleratedClassifieds(GetClassifiedAdsRequest request,
        List<Guid> showInListMetadataTypeIds, int pageIndex,
        int pageSize,
        AcceleratePlace acceleratePlace)
    {
        var acceleratedClassifiedAdFilterSpecification = new GetClassifiedAdsByFilterValuesSpecification(request.Filter,
            showInListMetadataTypeIds, pageIndex,
            pageSize, 0, acceleratePlace, true, "City",
            "Metadata.Type", "Metadata.Type.MetadataTypeConfig",
            "Metadata.Value",
            "Media", "AdAcceleratePackages");
        var acceleratedClassifieds = classifiedAdRepository.GetAll(acceleratedClassifiedAdFilterSpecification).ToList();
        return acceleratedClassifieds;
    }

    private int GetClassifiedsCount(GetClassifiedAdsRequest request,
        AcceleratePlace? acceleratePlace)
    {
        var acceleratedClassifiedAdFilterSpecification = new GetClassifiedAdsByFilterValuesSpecification(request.Filter,
            acceleratePlace);
        var acceleratedClassifiedsCount = classifiedAdRepository.Count(acceleratedClassifiedAdFilterSpecification);
        return acceleratedClassifiedsCount;
    }

    private List<MetadataTypeConfig> GetMetadataTypeConfigs()
    {
        const string cacheKey = "metadata_types_all";
        var cache = memoryCache.Get<List<MetadataTypeConfig>>(cacheKey);
        if (cache != null)
        {
            return cache;
        }

        var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigSpecification).ToList();

        var cacheEntryOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromHours(5));
        memoryCache.Set(cacheKey, metadataTypeConfigs, cacheEntryOptions);

        return metadataTypeConfigs;
    }

    private List<MetadataForm> GetMetadataForms(Guid categoryId)
    {
        string cacheKey = $"metadata_forms:{categoryId}";
        var cache = memoryCache.Get<List<MetadataForm>>(cacheKey);
        if (cache != null)
        {
            return cache;
        }

        var metadataTypesSpecification =
            new GetMetadataFormsByCategoryIdSpecification(categoryId, true, "MetadataType.MetadataValues", "MetadataType.MetadataTypeConfig");
        var metadataTypes = metadataFormRepository.GetAll(metadataTypesSpecification).OrderBy(o => o.Order).ToList();

        var cacheEntryOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromHours(5));
        memoryCache.Set(cacheKey, metadataTypes, cacheEntryOptions);

        return metadataTypes;
    }

    private List<Brand> GetBrandsByCategoryId(Guid categoryId)
    {
        var cacheKey = $"brands_category_id_{categoryId}";
        var cache = memoryCache.Get<List<Brand>>(cacheKey);
        if (cache != null)
        {
            return cache;
        }

        var brandsSpecification = new GetBrandsByCategoryIdSpecification(categoryId, "Models");
        var brands = brandRepository.GetAll(brandsSpecification).ToList();

        var cacheEntryOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromHours(5));
        memoryCache.Set(cacheKey, brands, cacheEntryOptions);
        return brands;
    }

    private List<City> GetAllCities()
    {
        const string cacheKey = "cities_all";
        var cache = memoryCache.Get<List<City>>(cacheKey);
        if (cache != null)
        {
            return cache;
        }

        var citiesSpecification = new GetAllCitiesSpecification("Towns");
        var cities = cityRepository.GetAll(citiesSpecification).ToList();

        var cacheEntryOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromHours(5));
        memoryCache.Set(cacheKey, cities, cacheEntryOptions);

        return cities;
    }

    private List<VehicleType> GetAllVehicleTypes()
    {
        const string cacheKey = "vehicles_all";
        var cache = memoryCache.Get<List<VehicleType>>(cacheKey);
        if (cache != null)
        {
            return cache;
        }

        var vehicleTypesSpecification = new GetAllVehicleSpecification();
        var vehicleTypes = vehicleTypeRepository.GetAll(vehicleTypesSpecification).ToList();

        var cacheEntryOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromHours(5));
        memoryCache.Set(cacheKey, vehicleTypes, cacheEntryOptions);

        return vehicleTypes;
    }

    private List<Category> GetAllCategories(CategoryType? categoryType)
    {
        var categoryTypeValue = categoryType.HasValue ? categoryType.Value.ToString() : "all";
        var cacheKey = $"categories_all_by_category_type_{categoryTypeValue}";
        var cache = memoryCache.Get<List<Category>>(cacheKey);
        if (cache != null)
        {
            return cache;
        }

        var categoriesSpecification = new GetAllCategoriesByTypeSpecification(categoryType, "ChildCategories");
        var categories = categoryRepository.GetAll(categoriesSpecification).ToList();

        var cacheEntryOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromHours(5));
        memoryCache.Set(cacheKey, categories, cacheEntryOptions);

        return categories;
    }

    private Category GetCategoryById(Guid categoryId)
    {
        var cacheKey = $"categories_id_{categoryId}";
        var cache = memoryCache.Get<Category>(cacheKey);
        if (cache != null)
        {
            return cache;
        }

        var categorySpecification = new GetCategoryByIdSpecification(categoryId, "ParentCategory");
        var category = categoryRepository.Get(categorySpecification);

        if (category == null)
        {
            throw new CategoryNotFoundException(ErrorMessages.CategoryNotFound);
        }

        var cacheEntryOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromHours(5));
        memoryCache.Set(cacheKey, category, cacheEntryOptions);
        return category;
    }

    private Category GetCategoryByType(CategoryType categoryType)
    {
        var cacheKey = $"categories_type_{categoryType}";
        var cache = memoryCache.Get<Category>(cacheKey);
        if (cache != null)
        {
            return cache;
        }

        var categorySpecification = new GetMainCategoryByTypeSpecification(categoryType);
        var category = categoryRepository.Get(categorySpecification);

        if (category == null)
        {
            throw new CategoryNotFoundException(ErrorMessages.CategoryNotFound);
        }

        var cacheEntryOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromHours(5));
        memoryCache.Set(cacheKey, category, cacheEntryOptions);
        return category;
    }
}