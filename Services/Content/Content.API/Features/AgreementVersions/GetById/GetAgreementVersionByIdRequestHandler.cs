using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Agreements;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementVersions.GetById;

public class GetAgreementVersionByIdRequestHandler(IAgreementVersionRepository agreementVersionRepository, IMapper mapper) : IRequestHandler<GetAgreementVersionByIdRequest, Response<GetAgreementVersionByIdResponse>>
{
    public Task<Response<GetAgreementVersionByIdResponse>> Handle(GetAgreementVersionByIdRequest request, CancellationToken cancellationToken)
    {
        var getAgreementVersionByIdSpecification = new GetAgreementVersionByIdSpecification(request.AgreementVersionId, false, "Agreement");
        var agreementVersion = agreementVersionRepository.Get(getAgreementVersionByIdSpecification);

        if (agreementVersion == null)
        {
            throw new AgreementVersionNotFoundException(ErrorMessages.AgreementVersionNotFound);
        }

        var result = mapper.Map<GetAgreementVersionByIdResponse>(agreementVersion);
        var response = new Response<GetAgreementVersionByIdResponse>(result);

        return Task.FromResult(response);
    }
}