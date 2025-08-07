using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAdLists;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAds.GetAll;

public class GetFavoriteClassifiedAdsByListIdRequestHandler(
    IFavoriteClassifiedAdGroupRepository favoriteClassifiedAdGroupRepository,
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IMapper mapper)
    : IRequestHandler<GetFavoriteClassifiedAdsByListIdRequest, Response<List<GetFavoriteClassifiedAdsByListIdResponse>>>
{
    public Task<Response<List<GetFavoriteClassifiedAdsByListIdResponse>>> Handle(
        GetFavoriteClassifiedAdsByListIdRequest request, CancellationToken cancellationToken)
    {
        var favoriteClassifiedAdListSpecification = new GetFavoriteClassifiedAdListByIdSpecification(request.AccountId,
            request.ListId, "FavoriteClassifiedAds");
        var favoriteClassifiedAdList = favoriteClassifiedAdGroupRepository.Get(favoriteClassifiedAdListSpecification);

        if (favoriteClassifiedAdList == null)
            throw new FavoriteClassifiedAdGroupNotFoundException(ErrorMessages.FavoriteClassifiedAdListNotFound);

        var classifiedAdIds = favoriteClassifiedAdList.FavoriteClassifiedAds.Select(s => s.ClassifiedAdId).ToList();
        
        var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigSpecification);
        var showInListMetadataTypeIds = metadataTypeConfigs.OrderBy(o => o.Order).Select(s => s.MetadataTypeId).ToList();

        var classifiedAdsSpecification = new GetClassifiedAdByIdSpecification(classifiedAdIds, showInListMetadataTypeIds, "Media", "City",
            "Metadata.Value", "Metadata.Type");
        var classifiedAds = classifiedAdRepository.GetAll(classifiedAdsSpecification).ToList();
        
        var result =
            mapper.Map<List<GetFavoriteClassifiedAdsByListIdResponse>>(classifiedAds);
        
        result.ForEach(f =>
        {
            f.Metadata = showInListMetadataTypeIds.Join(f.Metadata, o => o, i => i.MetadataTypeId, (o, i) => i)
                .ToList();
        });
        
        var response = new Response<List<GetFavoriteClassifiedAdsByListIdResponse>>(result);

        return Task.FromResult(response);
    }
}