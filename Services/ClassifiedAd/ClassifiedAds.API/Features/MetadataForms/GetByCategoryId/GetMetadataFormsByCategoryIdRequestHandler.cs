using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;
using MediatR;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataForms.GetByCategoryId;

public class GetMetadataFormsByCategoryIdRequestHandler(
    IMetadataFormRepository metadataFormRepository,
    IMetadataValueRepository metadataValueRepository,
    IMapper mapper)
    : IRequestHandler<GetMetadataFormsByCategoryIdRequest, Response<List<GetMetadataFormsByCategoryIdResponse>>>
{
    public Task<Response<List<GetMetadataFormsByCategoryIdResponse>>> Handle(
        GetMetadataFormsByCategoryIdRequest request, CancellationToken cancellationToken)
    {
        var metadataFormsSpecification =
            new GetMetadataFormsByCategoryIdSpecification(request.CategoryId, request.FormType);
        var metadataForms = metadataFormRepository.GetAll(metadataFormsSpecification);

        var result = mapper.Map<List<GetMetadataFormsByCategoryIdResponse>>(metadataForms);
        if (result.Count != 0)
        {
            foreach (var item in result)
            {
                var valuesSpecification = new GetMetadataValueByMetadataTypeIdSpecification(item.MetadataTypeId);
                var values = metadataValueRepository.GetAll(valuesSpecification);

                item.Options = values.OrderBy(o => o.Order).ThenBy(o => o.Value).Select(value =>
                    new MetadataFormOption(value.Value, value.MetadataValueId.ToString())).ToList();
            }
        }

        if (request.AccountType is not null && !request.GetWithoutAccountType)
        {
            var classifiedAdPostedUserMeta = result.FirstOrDefault(f => f.Label == "Kimden");
            if (classifiedAdPostedUserMeta != null)
            {
                if (request.AccountType == AccountType.Personal)
                {
                    var removeOptions = classifiedAdPostedUserMeta.Options.FirstOrDefault(f => f.Label != "Sahibinden");
                    if (removeOptions != null) classifiedAdPostedUserMeta.Options.Remove(removeOptions);
                }
                else
                {
                    var removeOptions = classifiedAdPostedUserMeta.Options.FirstOrDefault(f => f.Label == "Sahibinden");
                    if (removeOptions != null) classifiedAdPostedUserMeta.Options.Remove(removeOptions);
                }
            }

            var classifiedAdVehicleStatusMeta = result.FirstOrDefault(f => f.Label == "Araç Durumu");
            if (classifiedAdVehicleStatusMeta != null)
            {
                if (request.AccountType == AccountType.Personal)
                {
                    var removeOptions = classifiedAdVehicleStatusMeta.Options.FirstOrDefault(f => f.Label == "Yeni");
                    if (removeOptions != null) classifiedAdVehicleStatusMeta.Options.Remove(removeOptions);
                }
            }
        }

        var response = new Response<List<GetMetadataFormsByCategoryIdResponse>>(result);

        return Task.FromResult(response);
    }
}