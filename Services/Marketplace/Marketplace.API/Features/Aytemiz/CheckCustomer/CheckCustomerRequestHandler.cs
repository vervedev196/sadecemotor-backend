using AutoMapper;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions.AytemizExceptions;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using SadeceMotor.Shared.Services.Aytemiz;

namespace Marketplace.API.Features.Aytemiz.CheckCustomer;

public class CheckCustomerRequestHandler(IAytemizCrmService aytemizCrmService, IMapper mapper) : IRequestHandler<CheckCustomerRequest, Response<CheckCustomerResponse>>
{
    public async Task<Response<CheckCustomerResponse>> Handle(CheckCustomerRequest request, CancellationToken cancellationToken)
    {

        var existingCheck = await IdentityGrpcClient.GetAccountAttributes(request.AccountId, cancellationToken);
        if (existingCheck.Attributes.Count != 0)
        {
            var dict = existingCheck.Attributes.ToDictionary(a => a.Key);
            return new Response<CheckCustomerResponse>(new CheckCustomerResponse
            {
                CardNumber = dict.GetValueOrDefault("CardNumber")?.Value ?? string.Empty,
                PlateNumber = dict.GetValueOrDefault("PlateNumber")?.Value ?? string.Empty,
                RegistrationDate = DateTime.Parse(dict.GetValueOrDefault("RegistrationDate")?.Value ?? string.Empty),
                MobilePhone = dict.GetValueOrDefault("MobilePhone")?.Value ?? string.Empty
            });
        }
        
        var account = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (account is null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var response = await aytemizCrmService.GetMobilePaymentCustomer(account.Phone);
        if (response.Success)
        {
            return new Response<CheckCustomerResponse>(mapper.Map<CheckCustomerResponse>(response.Data));
        }

        return new Response<CheckCustomerResponse>(false, new List<string>
        {
            response.Data?.ResponseDescription ?? ErrorMessages.AytemizGenericException
        });
    }
}