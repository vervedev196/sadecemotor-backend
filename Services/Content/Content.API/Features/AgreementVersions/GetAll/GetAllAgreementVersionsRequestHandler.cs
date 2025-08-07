using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.Agreements;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementVersions.GetAll;

public class GetAllAgreementVersionsRequestHandler(IAgreementVersionRepository agreementVersionRepository, IMapper mapper) : IRequestHandler<GetAllAgreementVersionsRequest, Response<List<GetAllAgreementVersionsResponse>>>
{
    public Task<Response<List<GetAllAgreementVersionsResponse>>> Handle(GetAllAgreementVersionsRequest request, CancellationToken cancellationToken)
    {
        var agreementVersionsSpecification = new GetAgreementVersionByAgreementIdSpecification(request.AgreementId);
        var agreementModels = agreementVersionRepository.GetAll(agreementVersionsSpecification);

        var result = mapper.Map<List<GetAllAgreementVersionsResponse>>(agreementModels);
        var response = new Response<List<GetAllAgreementVersionsResponse>>(result);

        return Task.FromResult(response);
    }
}