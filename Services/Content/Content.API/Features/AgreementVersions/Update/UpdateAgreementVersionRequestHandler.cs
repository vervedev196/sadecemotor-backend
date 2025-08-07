using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Exceptions;
using Content.API.Specifications.Agreements;
using LinqKit;
using MediatR;

namespace Content.API.Features.AgreementVersions.Update;

public class UpdateAgreementVersionRequestHandler(IAgreementVersionRepository agreementVersionRepository) : IRequestHandler<UpdateAgreementVersionRequest>
{
    public async Task Handle(UpdateAgreementVersionRequest request, CancellationToken cancellationToken)
    {
        var agreementVersionModelSpecification = new GetAgreementVersionByIdSpecification(request.AgreementVersionId, false, "Agreement.AgreementVersions");
        var agreementVersionModel = agreementVersionRepository.Get(agreementVersionModelSpecification);

        if (agreementVersionModel == null)
        {
            throw new AgreementVersionNotFoundException(ErrorMessages.AgreementVersionNotFound);
        }

        if (agreementVersionModel.Status != AgreementStatusType.Passive)
        {
            throw new AgreementStatusNotValidForUpdateException(ErrorMessages.AgreementVersionNotStatusNotValidForUpdate);
        }

        if (request.Status == AgreementStatusType.Active)
            agreementVersionModel.Agreement.AgreementVersions.Where(version => version.Status == AgreementStatusType.Active).ForEach(version =>
            {
                version.SetEndedStatus(request.ModifiedBy);
                agreementVersionRepository.Update(version);
            });

        agreementVersionModel.Update(request.Content, request.Status, request.ModifiedBy);
        agreementVersionRepository.Update(agreementVersionModel);
        await agreementVersionRepository.SaveAsync(cancellationToken);
    }
}