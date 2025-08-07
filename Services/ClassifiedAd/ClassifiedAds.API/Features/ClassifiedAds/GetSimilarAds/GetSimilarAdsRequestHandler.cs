using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetSimilarAds;

public class GetSimilarAdsRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    IMapper mapper)
    : IRequestHandler<GetSimilarAdsRequest, Response<List<GetSimilarAdsResponse>>>
{
    public Task<Response<List<GetSimilarAdsResponse>>> Handle(GetSimilarAdsRequest request,
        CancellationToken cancellationToken)
    {
        var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigSpecification);
        var showInListMetadataTypeIds = metadataTypeConfigs.OrderBy(o => o.Order).Select(s => s.MetadataTypeId).ToList();

        var similarClassifiedAdSpecification = new GetClassifiedAdsSimilarSpecification(request.BrandId,
            request.BrandModeId, request.VehicleTypeId, showInListMetadataTypeIds, "City",
            "Metadata.Type",
            "Metadata.Value",
            "Media", "BrandModel", "AdAcceleratePackages");
        var similarClassifiedAds = classifiedAdRepository.GetAll(similarClassifiedAdSpecification).ToList();
        similarClassifiedAds = similarClassifiedAds.Where(s => s.ClassifiedAdId != request.ClassifiedAdId).ToList();
        
        var result = mapper.Map<List<GetSimilarAdsResponse>>(similarClassifiedAds);
        
        result.ForEach(f =>
        {
            f.Metadata = showInListMetadataTypeIds.Join(f.Metadata, o => o, i => i.MetadataTypeId, (o, i) => i)
                .ToList();
        });
        
        var response = new Response<List<GetSimilarAdsResponse>>(result);
        return Task.FromResult(response);
    }
}