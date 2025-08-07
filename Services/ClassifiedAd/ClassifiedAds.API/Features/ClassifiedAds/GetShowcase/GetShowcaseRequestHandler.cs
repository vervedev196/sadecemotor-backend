using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.VehicleTypes;
using MediatR;
using Microsoft.FeatureManagement;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetShowcase;

public class GetShowcaseRequestHandler(
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    ICategoryRepository categoryRepository,
    IVehicleTypeRepository vehicleTypeRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IElasticClassifiedAdRepository elasticClassifiedAdRepository,
    IMapper mapper,
    IFeatureManager featureManager) : IRequestHandler<GetShowcaseRequest, Response<List<GetShowcaseResponse>>>
{
    public async Task<Response<List<GetShowcaseResponse>>> Handle(GetShowcaseRequest request,
        CancellationToken cancellationToken)
    {
        if (request.VehicleTypeId != null)
        {
            var vehicleTypeSpecification = new GetVehicleTypeByIdSpecification(request.VehicleTypeId.Value);
            var hasVehicleType = vehicleTypeRepository.Any(vehicleTypeSpecification);

            if (!hasVehicleType)
            {
                throw new ProductTypeNotFoundException(ErrorMessages.ProductTypeNotFound);
            }
        }

        List <GetShowcaseResponse> result = [];
        var isShowcaseEnabled = await featureManager.IsEnabledAsync(FeatureConstants.EnableShowcase);

        if (isShowcaseEnabled)
        {
            var showcaseAds = await elasticClassifiedAdRepository.GetShowcase(true, request.VehicleTypeId, 16);
            var showcaseResult = mapper.Map<List<GetShowcaseResponse>>(showcaseAds.Documents);
            result.AddRange(showcaseResult);
        }

        if (result.Count < 16)
        {
            var showcaseClassifiedAdIds = result.Select(s => s.Id).ToList();
            var ads = await elasticClassifiedAdRepository.GetShowcase(false, request.VehicleTypeId, 16 - result.Count, showcaseClassifiedAdIds);
            var adsResult = mapper.Map<List<GetShowcaseResponse>>(ads.Documents);
            result.AddRange(adsResult);
        }
        
        var response = new Response<List<GetShowcaseResponse>>(result);
        return response;
    }

    private Response<List<GetShowcaseResponse>> OldHandlerBody(GetShowcaseRequest request)
    {
        //var showcaseClassifiedAds =  classifiedAdRepository.GetShowcaseItemsWithGrouping();

        var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigSpecification);
        var showInListMetadataTypeIds =
            metadataTypeConfigs.OrderBy(o => o.Order).Select(s => s.MetadataTypeId).ToList();

        var showcaseClassifiedAdsSpecification = new GetShowcaseClassifiedAdsByVehicleTypeSpecification(
            request.VehicleTypeId, showInListMetadataTypeIds, "City",
            "Metadata.Type",
            "Metadata.Value",
            "Media", "AdAcceleratePackages");

        var classifiedAds = classifiedAdRepository.GetAll(showcaseClassifiedAdsSpecification);

        var result = mapper.Map<List<GetShowcaseResponse>>(classifiedAds);

        result.ForEach(f =>
        {
            f.Metadata = showInListMetadataTypeIds.Join(f.Metadata, o => o, i => i.MetadataTypeId, (o, i) => i)
                .ToList();
        });

        var response = new Response<List<GetShowcaseResponse>>(result);
        return response;
    }
}