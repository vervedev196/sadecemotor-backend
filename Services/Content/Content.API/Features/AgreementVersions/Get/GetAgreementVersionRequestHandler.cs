using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.Agreements;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementVersions.Get;

public class GetAgreementVersionRequestHandler(IAgreementVersionRepository agreementVersionRepository, IMapper mapper) : IRequestHandler<GetAgreementVersionRequest, Response<List<GetAgreementVersionResponse>>>
{
    public Task<Response<List<GetAgreementVersionResponse>>> Handle(GetAgreementVersionRequest request, CancellationToken cancellationToken)
    {
        var agreementsSpecification = new GetAgreementVersionByIdSpecification(request.AgreementVersionId, true, "Agreement");
        var agreementModels = agreementVersionRepository.GetAll(agreementsSpecification);

        var result = mapper.Map<List<GetAgreementVersionResponse>>(agreementModels);
        var response = new Response<List<GetAgreementVersionResponse>>(result);

        return Task.FromResult(response);
    }
}