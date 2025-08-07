using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using Identity.API.Events.Account.Register;
using Identity.API.Exceptions;
using Identity.API.Services.ExternalLogin;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Authentication.ExternalRegister;

public class ExternalRegisterRequestHandler(
    IHttpContextAccessor httpContextAccessor,
    UserManager<Account> userManager,
    IOptionsSnapshot<List<ExternalLoginSettingModel>> externalOptions,
    IConfiguration configuration,
    IPublisher publisher,
    IBus bus) : IRequestHandler<ExternalRegisterRequest, SadeceMotor.Shared.Models.Response<ExternalRegisterResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<ExternalRegisterResponse>> Handle(ExternalRegisterRequest request, CancellationToken cancellationToken)
    {
        var externalLoginService = ExternalLoginFactory.GetProvider(request.Provider);

        if (externalLoginService == null)
        {
            throw new LoginProviderNotAcceptable(ErrorMessages.LoginProviderNotAcceptable);
        }

        var clientSetting = externalOptions.Value.FirstOrDefault(p => p.Provider.ToLower() == request.Provider);

        if (clientSetting == null)
        {
            throw new LoginProviderNotAcceptable(ErrorMessages.LoginProviderNotAcceptable);
        }

        var clientId = GetClientId(clientSetting);

        var payload = await externalLoginService.VerifyToken(clientId, request.IdToken);

        if (!payload.status || payload.data == null)
        {
            throw new ExternalLoginFailed(ErrorMessages.ExternalLoginFailed);
        }

        var info = new UserLoginInfo(request.Provider, payload.data.ExternalUserId, request.Provider);

        var account = await userManager.FindByLoginAsync(request.Provider, info.ProviderKey);

        if (account == null)
        {
            if (payload.data.Email == null)
            {
                throw new ExternalLoginFailed(ErrorMessages.ExternalLoginFailedEmailAddressIsNull);
            }

            var emailAccount = await userManager.FindByEmailAsync(payload.data.Email);

            if (emailAccount == null)
            {
                var userName = GenerateUserName(payload.data.Email);

                account = new Account
                {
                    Email = payload.data.Email,
                    EmailConfirmed = true,
                    UserName = userName,
                    FirstName = request.FirstName ?? payload.data.FirstName ?? " ",
                    LastName = request.LastName ?? payload.data.LastName ?? " ",
                    AccountType = AccountType.Personal,
                    Gender = GenderType.None,
                    AgreementDate = DateTime.UtcNow,
                    CommunicationPermissionDate = request.CommunicationPermission == true ? DateTime.UtcNow : (DateTime?)null
                };

                var result = await userManager.CreateAsync(account);
                if (result.Errors.Any())
                {
                    throw new IdentityResultException(result.Errors.Select(p => p.Description));
                }

                await userManager.AddToRoleAsync(account, "USER");
                var addLoginResult = await userManager.AddLoginAsync(account, info);
                if (addLoginResult.Errors.Any())
                {
                    throw new IdentityResultException(result.Errors.Select(p => p.Description));
                }

                await publisher.Publish(new AccountCreatedEvent(account.Id), cancellationToken);
                await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountCreatedEvent(account.Id, account.Email, account.FirstName, account.LastName, account.PhoneNumber),
                    cancellationToken: cancellationToken);
            }
            else
            {
                if (emailAccount.AccountType == AccountType.Business)
                {
                    throw new ExternalLoginFailed(ErrorMessages.ExternalLoginFailedBusinessAccount);
                }

                var result = await userManager.AddLoginAsync(emailAccount, info);
                if (result.Errors.Any())
                {
                    throw new IdentityResultException(result.Errors.Select(p => p.Description));
                }
            }
        }

        return new SadeceMotor.Shared.Models.Response<ExternalRegisterResponse>(new ExternalRegisterResponse { AccountId = account.Id });
    }

    private string GenerateUserName(string email)
    {
        var userName = email.ClearForUserName();
        userName = $"{userName}{Random.Shared.Next(0, 9999)}";
        var account = userManager.Users.Any(p => p.UserName == userName);
        return account ? GenerateUserName(email) : userName;
    }

    private string GetClientId(ExternalLoginSettingModel clientSetting)
    {
        var deviceType = httpContextAccessor.HttpContext!.Request.Headers["x-client-type"].ToString();
        return deviceType switch
        {
            "ios" => clientSetting.AppleClientId,
            "web" => clientSetting.WebClientId,
            "android" => clientSetting.GoogleClientId,
            _ => ""
        };
    }
}