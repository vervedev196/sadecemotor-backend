using System.Globalization;
using AutoMapper;
using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.AccountAttributes;
using Identity.Data.Relational.Specifications.Accounts;
using MediatR;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services.Aytemiz;
using SadeceMotor.Shared.Services.Aytemiz.RequestModels;
using Identity.Data.Relational.Entities;

namespace Identity.API.Features.Aytemiz.RegisterAytemizCustomer;

public class RegisterAytemizCustomerRequestHandler(
    IAccountRepository accountRepository,
    IAccountAttributeRepository accountAttributeRepository,
    IAytemizCrmService aytemizCrmService,
    IMapper mapper) : IRequestHandler<RegisterAytemizCustomerRequest, Response<RegisterAytemizCustomerResponse>>
{
    public async Task<Response<RegisterAytemizCustomerResponse>> Handle(RegisterAytemizCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var account = accountRepository.Get(new GetAccountByIdSpecification(request.AccountId));
        if (account == null) throw new AccountNotFoundException(ErrorMessages.AccountNotFound);

        var existingCheck = accountAttributeRepository.Any(new GetAccountAttributesByAccountIdSpecification(
            request.AccountId, [AccountAttributeScopes.Aytemiz]));
        
        if (existingCheck) throw new AytemizRegistrationAlreadyExistsException(ErrorMessages.AytemizAccountAlreadyRegistered);

        var serviceRequest = mapper.Map<CreateMobilePaymentCustomer>(request);

        var customerId =
            new AccountAttributes(AccountAttributeScopes.Aytemiz, request.AccountId, "CustomerId", "int", "00");
        accountAttributeRepository.Add(customerId);
        await accountAttributeRepository.SaveAsync(cancellationToken);
        
        serviceRequest.SetCustomerId(customerId.AccountCustomerId);
        serviceRequest.SetAgreementApproval(DateTime.UtcNow);
        
        var serviceResponse = await aytemizCrmService.CreateMobilePaymentCustomer(serviceRequest);
        if (!serviceResponse.Success)
        {
            var result = mapper.Map<Response<RegisterAytemizCustomerResponse>>(serviceResponse);
            return result;
        }

        var attributeList = new List<AccountAttributes>
        {
            new(AccountAttributeScopes.Aytemiz, request.AccountId,"CardNumber", "string", serviceResponse.Data.CardNumber),
            new(AccountAttributeScopes.Aytemiz, request.AccountId,"RegistrationDate", "DateTime",serviceResponse.Data.RegistrationDate.ToString(CultureInfo.InvariantCulture))
        };

        var registrationInfo = request.GetType().GetProperties();

        foreach (var info in registrationInfo)
        {
            attributeList.Add(new(AccountAttributeScopes.Aytemiz, request.AccountId, info.Name,info.PropertyType.ToString(),
                info.GetValue(request)?.ToString() ?? string.Empty));
        }

        accountAttributeRepository.AddRange(attributeList);
        customerId.SetValue(customerId.AccountCustomerId.ToString());
        
        
        accountAttributeRepository.Update(customerId);
        await accountAttributeRepository.SaveAsync(cancellationToken);

        return new Response<RegisterAytemizCustomerResponse>(mapper.Map<RegisterAytemizCustomerResponse>(serviceResponse.Data));
    }
}