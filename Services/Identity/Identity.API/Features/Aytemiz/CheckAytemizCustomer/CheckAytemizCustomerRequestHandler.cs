using AutoMapper;
using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Aytemiz.CheckAytemizCustomer;

public class CheckAytemizCustomerRequestHandler(
    IAccountRepository accountRepository,
    IMapper mapper) : IRequestHandler<CheckAytemizCustomerRequest, Response<CheckAytemizCustomerResponse>>
{
    public async Task<Response<CheckAytemizCustomerResponse>> Handle(CheckAytemizCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var account = accountRepository.Get(new GetAccountByIdSpecification(request.AccountId, ["AccountAttributes"]));
        if (account == null) throw new AccountNotFoundException(ErrorMessages.AccountNotFound);

        //No registration
        if (account.AccountAttributes.Count == 0) return new Response<CheckAytemizCustomerResponse>();
        
        var dict = account.AccountAttributes.ToDictionary(a => a.Key);
        return new Response<CheckAytemizCustomerResponse>(new CheckAytemizCustomerResponse
        {
            CardNumber = dict.GetValueOrDefault("CardNumber")?.Value ?? string.Empty,
            PlateNumber = dict.GetValueOrDefault("PlateNumber")?.Value ?? string.Empty,
            RegistrationDate = DateTime.TryParse(dict.GetValueOrDefault("RegistrationDate")?.Value,out var date) ? date : null,
            MobilePhone = dict.GetValueOrDefault("MobilePhone")?.Value ?? string.Empty
        });
    }
}