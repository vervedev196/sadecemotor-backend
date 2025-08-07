using System.Text;
using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.API.Features.ClassifiedAds.GetPreview;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetByNumber;

public class GetByNumberRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    IFavoriteClassifiedAdRepository favoriteClassifiedAdRepository,
    IMetadataFormRepository metadataFormRepository,
    IMemoryCache memoryCache,
    IMapper mapper)
    : IRequestHandler<GetByNumberRequest, Response<GetByNumberResponse>>
{
    public async Task<Response<GetByNumberResponse>> Handle(GetByNumberRequest request,
        CancellationToken cancellationToken)
    {
        GetByNumberResponse? result = null;

        var cacheKey = CacheKeys.ClassifiedAdDetail(request.ClassifiedAdNumber);
        result = memoryCache.Get<GetByNumberResponse>(cacheKey);
        if (result != null)
        {
            var cachedResponse = new Response<GetByNumberResponse>(result.Clone());
            PrepareFavoriteStatus(request, cachedResponse);
            return cachedResponse;
        }

            var classifiedAdSpecification = new GetClassifiedAdByNumberSpecification(request.ClassifiedAdNumber,
                "Brand",
                "BrandModel",
                "BrandModel.VehicleType",
                "Category",
                "City",
                "Town",
                "Metadata.Type",
                "Metadata.Value",
                "Media",
                "AdAcceleratePackages.AcceleratePackagePrice.AcceleratePackage");
            var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

            if (classifiedAd == null || classifiedAd.Status != ClassifiedAdStatusType.Active)
            {
                throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
            }

            var metadataForms = new GetMetadataFormsByCategoryIdSpecification(classifiedAd.CategoryId,
                [MetadataFormType.Detail, MetadataFormType.AdditionalDetail]);
            var metadataForm = metadataFormRepository.GetAll(metadataForms);

            result = mapper.Map<GetByNumberResponse>(classifiedAd);

            if (metadataForm != null && metadataForm.Any())
            {
                result.Metadata = metadataForm.Where(w => w.FormType == MetadataFormType.Detail).OrderBy(o => o.Order)
                    .Select(s => s.MetadataTypeId)
                    .Join(result.Metadata, o => o, i => i.MetadataTypeId, (o, i) => i)
                    .ToList();

                result.AdditionalMetadata = metadataForm.Where(w => w.FormType == MetadataFormType.AdditionalDetail)
                    .OrderBy(o => o.Order).Select(s => s.MetadataTypeId)
                    .Join(result.AdditionalMetadata, o => o, i => i.MetadataTypeId, (o, i) => i)
                    .ToList();
            }

            PrepareMetadata(result);


            var cacheResult = memoryCache.Set(cacheKey, result, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1),
                
            });

        var response = new Response<GetByNumberResponse>(cacheResult.Clone());
        PrepareFavoriteStatus(request, response);
        return response;
    }

    private void PrepareFavoriteStatus(GetByNumberRequest request, Response<GetByNumberResponse> result)
    {
        var favoriteClassifiedAdSpecification =
            new GetFavoriteClassifiedAdByClassifiedAdIdSpecification(request.AccountId, result.Data.Id);
        var favoriteClassifiedAdStatus = favoriteClassifiedAdRepository.Get(favoriteClassifiedAdSpecification);

        if (favoriteClassifiedAdStatus == null)
        {
            result.Data.PriceChange = [];
        }
        else
        {
            result.Data.FavoriteDatePrice = result.Data.PriceChange.OrderByDescending(o => o.Date)
                .FirstOrDefault(w => w.Date < favoriteClassifiedAdStatus.CreatedUtc)?.Price;
            result.Data.FavoriteDate = favoriteClassifiedAdStatus.CreatedUtc;
            result.Data.PriceChange = result.Data.PriceChange.Where(w => w.Date > result.Data.FavoriteDate)
                .OrderByDescending(o => o.Date).ToList();
        }
    }

    private void PrepareMetadata(GetByNumberResponse result)
    {
        var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigSpecification);
        var showInListMetadataTypeIds =
            metadataTypeConfigs.OrderBy(o => o.Order).Select(s => s.MetadataTypeId).ToList();

        result.FeaturedMetadata = result.Metadata.Where(w =>
                w.MetadataTypeId != null && showInListMetadataTypeIds.Contains(w.MetadataTypeId.Value))
            .ToList();

        result.FeaturedMetadata = showInListMetadataTypeIds
            .Join(result.FeaturedMetadata, o => o, i => i.MetadataTypeId.Value, (o, i) => i).ToList();
    }
}