using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Exceptions;
using Content.API.Specifications.Agreements;
using LinqKit;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementVersions.Create;

public class CreateAgreementVersionRequestHandler(IAgreementVersionRepository agreementVersionRepository, IAgreementRepository agreementRepository, IMapper mapper)
    : IRequestHandler<CreateAgreementVersionRequest, Response<CreateAgreementVersionResponse>>
{
    public async Task<Response<CreateAgreementVersionResponse>> Handle(CreateAgreementVersionRequest request,
        CancellationToken cancellationToken)
    {
        var getAgreementVersionByIdSpecification = new GetAgreementByAgreementTypeSpecification(request.AgreementType, "AgreementVersions");
        var agreement = agreementRepository.Get(getAgreementVersionByIdSpecification);

        if (agreement == null)
        {
            throw new AgreementNotFoundException(ErrorMessages.AgreementNotFound);
        }

        if (request.Status == AgreementStatusType.Ended)
        {
            throw new AgreementStatusNotValidForCreateException(ErrorMessages.AgreementVersionNotStatusNotValidForUpdate);
        }

        if (request.Status == AgreementStatusType.Active)
            agreement.AgreementVersions.Where(version => version.Status == AgreementStatusType.Active).ForEach(version =>
            {
                version.SetEndedStatus(request.CreatedBy);
                agreementVersionRepository.Update(version);
            });

        var agreementModel = new AgreementVersion(agreement.AggrementId, request.Content, agreement.AgreementVersions.Count + 1, request.Status, request.CreatedBy);
        agreementVersionRepository.Add(agreementModel);
        await agreementVersionRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateAgreementVersionResponse>(agreementModel);
        var response = new Response<CreateAgreementVersionResponse>(result);

        return response;
    }
}