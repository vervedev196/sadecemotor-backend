using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.VehicleTypes;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetShowcaseList;

public class GetShowcaseListRequestHandler(
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    ICategoryRepository categoryRepository,
    IVehicleTypeRepository vehicleTypeRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IElasticClassifiedAdRepository elasticClassifiedAdRepository,
    IMapper mapper) : IRequestHandler<GetShowcaseListRequest, PagedResponse<GetShowcaseListResponse>>
{
    public async Task<PagedResponse<GetShowcaseListResponse>> Handle(GetShowcaseListRequest request,
        CancellationToken cancellationToken)
    {
        Guid? individualSellerTypeId = null, individualSellerValueId = null;
        
        if (request.OnlyIndividualSeller is true)
        {
            var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByConstantTypeSpecification(MetadataConstantType.AccountType, "MetadataType", "MetadataType.MetadataValues");
            var metadataTypeConfig = metadataTypeConfigRepository.Get(metadataTypeConfigSpecification);
            
            if (metadataTypeConfig is not null)
            {
                individualSellerTypeId = metadataTypeConfig.MetadataTypeId;
                individualSellerValueId = metadataTypeConfig.MetadataType?.MetadataValues?.FirstOrDefault(x => x.Value == "Sahibinden")?.MetadataValueId;
            }
        }
        
        var showcaseAds = await elasticClassifiedAdRepository.GetShowcaseList(request.CategoryType,
            request.CityId, request.TownId, request.DateRangeByDay, request.OnlyNewListings,
            individualSellerTypeId, individualSellerValueId, request.OrderBy, request.PageIndex - 1, request.PageSize);
        var result = mapper.Map<List<GetShowcaseListResponse>>(showcaseAds.Documents);
        var response = new PagedResponse<GetShowcaseListResponse>(result, (int)showcaseAds.Total, request.PageIndex, request.PageSize);

        return response;
    }

    public bool ClassifiedAdFilterOrder { get; set; }
}