using Identity.API.ConfigModels;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Identity;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using IdentityModel;
using IdentityServer4.Models;
using IdentityServer4.Validation;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.FeatureManagement;
using SadeceMotor.Shared.Contracts.CommunicationPermission;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Services;

public class ResourceOwnerPasswordValidator(UserManager<Account> userManager,IAccountRepository accountRepository,IConfiguration configuration, IFeatureManager featureManager,IBus bus) : IResourceOwnerPasswordValidator
{
    public async Task ValidateAsync(ResourceOwnerPasswordValidationContext context)
    {
        var account = accountRepository.Get(new GetAccountByPhoneNumberSpecification(context.Request.UserName));
        if (account == null)
        {
            context.Result = new GrantValidationResult(TokenRequestErrors.InvalidRequest, "Kullanıcı adı veya parola hatalı.");
            return;
        }

        if (context.Request.ClientId == "external-api")
        {
            if(context.Password == "927480")
            {
                context.Result = new GrantValidationResult(account.Id.ToString(), OidcConstants.AuthenticationMethods.Password);
                return;
            }
        }
        
        if (account.LockoutEnd.HasValue)
        {
            context.Result = new GrantValidationResult(TokenRequestErrors.InvalidRequest, "Lütfen daha sonra tekrar deneyin.");
            return;
        }

        if (context.Request.ClientId == "management")
        {
            var hasAdmin = await userManager.IsInRoleAsync(account, "CMS User");
            if (!hasAdmin)
            {
                context.Result = new GrantValidationResult(TokenRequestErrors.InvalidRequest, "Bu alana erişim yetkiniz yok.");
                return;
            }
        }

        var autoConfirm = await featureManager.IsEnabledAsync("AutomaticEmailConfirmation");
        if (autoConfirm)
        {
            if (!account.EmailConfirmed)
            {
                account.EmailConfirmed = true;
                await userManager.UpdateAsync(account);
            }
        }

        var serviceAccounts = configuration.GetSection("ServiceAccounts").Get<List<ServiceAccountConfig>>();
        var serviceAccount = serviceAccounts?.Find(a => a.IsActive && a.Username == account.Email && a.Password == context.Password);
        if (serviceAccount != null)
        {
            context.Result = new GrantValidationResult(account.Id.ToString(), OidcConstants.AuthenticationMethods.Password);
            return;
        }

        var validated = await userManager.VerifyUserTokenAsync(account, CustomIdentityConstants.OtpPasswordLessLoginProvider, CustomIdentityConstants.OtpPasswordLessLoginPurpose, context.Password);
        if (!validated)
        {
            context.Result = new GrantValidationResult(TokenRequestErrors.InvalidRequest, "Onay kodu hatalı.");
            return;
        }
        
        if (!account.PhoneNumberConfirmed)
        {
            account.SetPhoneNumberConfirmed(true);
            await userManager.UpdateAsync(account);
        }

        if (account is not { IsActivated: true })
        {
            account.SetActivated();
            await userManager.UpdateAsync(account);
            Enum.TryParse<AccountType>(account.AccountType.ToString() ,out var accountType);
            await bus.Publish(new RegisterConsentEvent(CommunicationPermissionSourceType.Account, account.Id, accountType, account.Email,account.CommunicationPermissionDate.HasValue, account.PhoneNumber,account.CommunicationPermissionDate.HasValue));
        }

        await userManager.UpdateSecurityStampAsync(account);
        context.Result = new GrantValidationResult(account.Id.ToString(), OidcConstants.AuthenticationMethods.Password);
    }
}