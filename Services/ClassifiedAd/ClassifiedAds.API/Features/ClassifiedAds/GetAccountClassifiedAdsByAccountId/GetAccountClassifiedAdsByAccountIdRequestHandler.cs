using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using Grpc.Net.Client;
using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Protos;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAdsByAccountId;

public class GetAccountClassifiedAdsByAccountIdRequestHandler(
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    IFavoriteClassifiedAdRepository  favoriteClassifiedAdRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IMapper mapper) : IRequestHandler<GetAccountClassifiedAdsByAccountIdRequest, PagedResponse<GetAccountClassifiedAdsByAccountIdResponse>>
{
    public Task<PagedResponse<GetAccountClassifiedAdsByAccountIdResponse>> Handle(GetAccountClassifiedAdsByAccountIdRequest request,
        CancellationToken cancellationToken)
    {
        var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigSpecification);
        var showInListMetadataTypeIds = metadataTypeConfigs.OrderBy(o => o.Order).Select(s => s.MetadataTypeId).ToList();

        var classifiedAdsSpecification = new GetClassifiedAdByCustomerIdSpecification(request.AccountId,
            showInListMetadataTypeIds, true, request.OrderBy, request.CategoryType, request.PageIndex - 1, request.PageSize, "Metadata", "Media", "City", "Town",
            "Category", "Metadata.Value", "Metadata.Type");
        var totalCount = classifiedAdRepository.Count(classifiedAdsSpecification);
        var classifiedAds = classifiedAdRepository.GetAll(classifiedAdsSpecification).ToList();
        
        var result = mapper.Map<List<GetAccountClassifiedAdsByAccountIdResponse>>(classifiedAds);

        result.ForEach(f =>
        {
            f.Metadata = showInListMetadataTypeIds.Join(f.Metadata, o => o, i => i.MetadataTypeId, (o, i) => i)
                .ToList();
        });
        
        var response = new PagedResponse<GetAccountClassifiedAdsByAccountIdResponse>(result, totalCount,
            request.PageIndex,
            request.PageSize);

        return Task.FromResult(response);
    }
}