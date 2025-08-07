using Identity.API.Constants;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Identity.Accounts;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.BusinessAccounts.UpdateBusinessInfo;

public class
    UpdateBusinessInfoRequestHandler(IBusinessAccountRepository businessAccountRepository, IStorage storage, IBus bus) : IRequestHandler<UpdateBusinessInfoRequest>
{
    public async Task Handle(UpdateBusinessInfoRequest request,
        CancellationToken cancellationToken)
    {
        var businessAccountSpecification = new GetBusinessAccountByAccountIdSpecification(request.AccountId);
        var businessAccount = businessAccountRepository.Get(businessAccountSpecification);

        if (businessAccount == null)
        {
            throw new BusinessAccountNotFoundException(ErrorMessages.BusinessAccountNotFound);
        }

        var taxCertificateUrl = request.TaxCertificateFile != null
            ? await storage.UploadFileAsync($"identity-service/store/{businessAccount.BusinessAccountId}", request.TaxCertificateFile)
            : businessAccount.TaxCertificateUrl;
        var authorizedSignaturesUrl = request.AuthorizedSignaturesFile != null
            ? await storage.UploadFileAsync($"identity-service/store/{businessAccount.BusinessAccountId}", request.AuthorizedSignaturesFile)
            : businessAccount.AuthorizedSignaturesUrl;
        var complianceCertificateUrl = request.ComplianceCertificateFile != null
            ? await storage.UploadFileAsync($"identity-service/store/{businessAccount.BusinessAccountId}", request.ComplianceCertificateFile)
            : businessAccount.ComplianceCertificateUrl;
        
        businessAccount.SetBusinessInfo(request.Type, request.CommercialTitle, request.City, request.Town, request.Address,
            request.TaxAdministration, request.TaxNumber, request.IdentityNumber, request.LandPhone, request.MersisNumber,
            request.KepAddress, taxCertificateUrl, authorizedSignaturesUrl, complianceCertificateUrl);
        businessAccountRepository.Update(businessAccount);
        await businessAccountRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new AccountUpdatedEvent(businessAccount.AccountId), cancellationToken: cancellationToken);
    }
}