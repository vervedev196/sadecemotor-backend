using AutoMapper;
using Identity.API.Constants;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.Accounts;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MediatR;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace Identity.API.Features.Accounts.GetProfileById;

public class GetProfileByIdRequestHandler(
    IAccountRepository accountRepository,
    IBusinessAccountRepository businessAccountRepository,
    IMapper mapper) : IRequestHandler<GetProfileByIdRequest, Response<GetProfileByIdResponse>>
{
    public async Task<Response<GetProfileByIdResponse>> Handle(GetProfileByIdRequest request,
        CancellationToken cancellationToken)
    {
        var accountSpecification = new GetAccountByIdSpecification(request.AccountId, "BusinessAccount");
        var account = accountRepository.Get(accountSpecification);

        if (account == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }
        var result = mapper.Map<GetProfileByIdResponse>(account);

        if(request.ClassifiedAdId.HasValue)
        {
            var classifiedAdSummary = await ClassifiedAdGrpcClient.GetClassifiedAdSummary(request.ClassifiedAdId.Value, cancellationToken);
            if(classifiedAdSummary != null && classifiedAdSummary.CommunicationPreference == CommunicationPreferenceType.Message.ToString())
            {
                result.PhoneNumber = null;
            }
        }
        else if(account.AccountType == AccountType.Personal)
        {
            result.PhoneNumber = null;
        }

        if (account.AccountType == AccountType.Business)
        {
            await GetBusinessLocationAsync(request, result);
        }
        
        var response = new Response<GetProfileByIdResponse>(result);
        return response;
    }

    private async Task GetBusinessLocationAsync(GetProfileByIdRequest request, GetProfileByIdResponse result)
    {
        var businessAccountSpecification = new GetBusinessAccountByAccountIdSpecification(request.AccountId);
        var businessAccount = businessAccountRepository.Get(businessAccountSpecification);
        result.LandPhone = businessAccount.LandPhone;

        if (businessAccount.CityId != null && businessAccount.TownId != null)
        {
            var location =
                await ClassifiedAdGrpcClient.GetLocationInfo(businessAccount.CityId.Value,
                    businessAccount.TownId.Value);
            result.Location = new GetProfileByIdLocation
            {
                City = location.CityName,
                Town = location.TownName
            };
        }
    }
}