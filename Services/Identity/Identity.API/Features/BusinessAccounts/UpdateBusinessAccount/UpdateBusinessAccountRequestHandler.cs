using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Contracts.Identity.Accounts;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.BusinessAccounts.UpdateBusinessAccount;

public class UpdateBusinessAccountRequestHandler(
    IBusinessAccountRepository businessAccountRepository,
    UserManager<Account> userManager,
    IStorage storage,
    IBus bus) : IRequestHandler<UpdateBusinessAccountRequest>
{
    public async Task Handle(UpdateBusinessAccountRequest request, CancellationToken cancellationToken)
    {
        var businessAccountByAccountIdSpecification =
            new GetBusinessAccountByAccountIdSpecification(request.AccountId, "Account");
        var businessAccount = businessAccountRepository.Get(businessAccountByAccountIdSpecification);

        if (businessAccount == null)
        {
            throw new BusinessAccountNotFoundException(ErrorMessages.BusinessAccountNotFound);
        }

        var storeLogoUrl = request.StoreLogo != null
            ? await storage.UploadFileAsync("identity-service/store", request.StoreLogo)
            : businessAccount.StoreLogoUrl;

        var taxCertificateUrl = request.TaxCertificateFile != null
            ? await storage.UploadFileAsync("identity-service/store", request.TaxCertificateFile)
            : businessAccount.TaxCertificateUrl;
        var authorizedSignaturesUrl = request.AuthorizedSignatures != null
            ? await storage.UploadFileAsync($"identity-service/store/{businessAccount.BusinessAccountId}",
                request.AuthorizedSignatures)
            : businessAccount.AuthorizedSignaturesUrl;
        var complianceCertificateUrl = request.ComplianceCertificate != null
            ? await storage.UploadFileAsync($"identity-service/store/{businessAccount.BusinessAccountId}",
                request.ComplianceCertificate)
            : businessAccount.ComplianceCertificateUrl;


        // update business account
        businessAccount.UpdateBusinessAccount(request.Type, request.Email, request.Name, request.StoreName,
            request.StoreDescription, request.CommercialTitle, request.Address, request.CityId, request.TownId,
            request.KepAddress, request.TaxAdministration, request.TaxNumber, request.IdentityNumber, request.Phone,
            request.LandPhone, request.MersisNumber, taxCertificateUrl, authorizedSignaturesUrl,
            complianceCertificateUrl, storeLogoUrl, request.AccountId.ToString());

        // update account
        var account = await userManager.FindByIdAsync(businessAccount.AccountId.ToString());
        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        businessAccountRepository.Update(businessAccount);

        account.UpdateAccount(request.FirstName, request.LastName, request.UserName, request.Email, request.ModifiedBy);
        await userManager.UpdateAsync(account);

        await bus.Publish(new AccountUpdatedEvent(account.Id), cancellationToken: cancellationToken);
    }
}