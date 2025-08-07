using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.Agreements;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementVersions.GetLastVersionByType;

public class GetLastVersionByTypeAgreementVersionRequestHandler(IAgreementVersionRepository agreementVersionRepository, IMapper mapper) : IRequestHandler<GetLastVersionByTypeAgreementVersionRequest, Response<GetLastVersionByTypeAgreementVersionResponse>>
{
    public Task<Response<GetLastVersionByTypeAgreementVersionResponse>> Handle(GetLastVersionByTypeAgreementVersionRequest request, CancellationToken cancellationToken)
    {
        var agreementsSpecification = new GetAgreementVersionByIdSpecification(request.AgreementType, true, "Agreement");
        var agreementModels = agreementVersionRepository.Get(agreementsSpecification);

        var result = mapper.Map<GetLastVersionByTypeAgreementVersionResponse>(agreementModels);
        var response = new Response<GetLastVersionByTypeAgreementVersionResponse>(result);

        return Task.FromResult(response);
    }
}