using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.AccountEidses;
using Identity.Data.Relational.Specifications.Accounts;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MediatR;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services.Eids;
using SadeceMotor.Shared.Services.Eids.Models;

namespace Identity.API.Features.Eids.Validate;

public class EidsValidationRequestHandler(IAccountRepository accountRepository, IBusinessAccountRepository businessAccountRepository, IAccountEidsRepository accountEidsRepository, IEidsClient eidsClient)
    : IRequestHandler<EidsValidationRequest, Response<PersonInformationResponse>>
{
    public async Task<Response<PersonInformationResponse>> Handle(EidsValidationRequest request, CancellationToken cancellationToken)
    {
        var accountSpecification = new GetAccountByIdSpecification(request.AccountId);
        var account = accountRepository.Get(accountSpecification);

        if (account == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        if (string.IsNullOrWhiteSpace(account.PhoneNumber))
        {
            throw new PhoneNumberMustBeValidException(ErrorMessages.PhoneNumberMustBeValid);
        }

        string? tax = null;

        if (account.AccountType == AccountType.Business)
        {
            var businessAccountSpecification = new GetBusinessAccountByAccountIdSpecification(request.AccountId);
            var businessAccount = businessAccountRepository.Get(businessAccountSpecification);

            if (businessAccount == null)
            {
                throw new BusinessAccountNotFoundException(ErrorMessages.BusinessAccountNotFound);
            }

            if (string.IsNullOrWhiteSpace(businessAccount.TaxNumber))
            {
                throw new TaxNumberMustBeValidException(ErrorMessages.TaxNumberMustBeValid);
            }

            tax = businessAccount.TaxNumber;
        }

        //Check with phone number for multiple Eids authorization
        var eidsCheck = accountEidsRepository.Get(new GetAccountEidsByPhoneNumberSpecification(account.PhoneNumber));
        
        if (eidsCheck != null)
        {
            throw new AccountAlreadyValidatedException($"{account.PhoneNumber} {ErrorMessages.AccountAlreadyValidated}");
        }
        
        var result = await eidsClient.GetPersonInformationAsync(request.YetkiKodu, tax, account.PhoneNumber, cancellationToken);
        if (!string.IsNullOrWhiteSpace(result.ErrorMessage))
        {
            throw new EidsValidationException(result.ErrorMessage);
        }
        
        var eidsSpecification = new GetAccountEidsByAccountIdSpecification(request.AccountId);
        var eids = accountEidsRepository.Get(eidsSpecification);   
        
        if (eids == null)
        {
            eids = new AccountEids(account.Id, result.UserCode, result.FirstName, result.LastName,account.PhoneNumber);
            accountEidsRepository.Add(eids);
        }
        else
        {
            eids.Update(result.UserCode, result.FirstName, result.LastName);
            accountEidsRepository.Update(eids);
        }
        
        await accountEidsRepository.SaveAsync(cancellationToken);

        var response = new Response<PersonInformationResponse>(result);
        return response;
    }
}