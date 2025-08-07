using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.API.Services.ExternalLogin;
using IdentityServer4.Models;
using IdentityServer4.Validation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Services;

public class ExternalGrantValidator(IHttpContextAccessor httpContext, UserManager<Account> userManager, IOptionsSnapshot<List<ExternalLoginSettingModel>> externalOptions, IConfiguration configuration) : IExtensionGrantValidator
{
    public async Task ValidateAsync(ExtensionGrantValidationContext context)
    {
        var provider = context.Request.Raw.Get("provider");
        var identityToken = context.Request.Raw.Get("identity_token");
        
        if (provider == null)
        {
            context.Result = new GrantValidationResult(TokenRequestErrors.InvalidRequest, "Sağlayıcı bilgisi boş olamaz.");
            return;
        }
        
        if (identityToken == null)
        {
            context.Result = new GrantValidationResult(TokenRequestErrors.InvalidRequest, "Kimlik anahtarı boş olamaz.");
            return;
        }

        var externalLoginService = ExternalLoginFactory.GetProvider(provider);

        if (externalLoginService == null)
        {
            context.Result = new GrantValidationResult(TokenRequestErrors.InvalidRequest, "Sağlayıcı desteklenmiyor.");
            return;
        }
    
        var clientSetting = externalOptions.Value.FirstOrDefault(p => p.Provider.ToLower() == provider);

        if(clientSetting == null)
        {
            context.Result = new GrantValidationResult(TokenRequestErrors.InvalidRequest, "Geçersiz istemci ayarı.");
            return;
        }
        
        var clientId = GetClientId(clientSetting);

        var payload = await externalLoginService.VerifyToken(clientId, identityToken);

        if (!payload.status || payload.data == null)
        {
            context.Result = new GrantValidationResult(TokenRequestErrors.InvalidRequest, "Geçersiz kimlik anahtarı.");
            return;
        }

        var account = await userManager.FindByLoginAsync(provider, payload.data.ExternalUserId);

        if (account == null)
        {
            context.Result = new GrantValidationResult(TokenRequestErrors.InvalidRequest, "Kullanıcı bulunamadı.");
            return;
        }

        if (account.AccountType == AccountType.Business)
        {
            context.Result = new GrantValidationResult(TokenRequestErrors.InvalidRequest, "Bu giriş türü kurumsal kullanıcı için uygun değil!");
            return;
        }

        context.Result = new GrantValidationResult(account.Id.ToString(), GrantType);
    }

    private string GetClientId(ExternalLoginSettingModel clientSetting)
    {
        var deviceType = httpContext.HttpContext!.Request.Headers["x-client-type"].ToString();
        return deviceType switch
        {
            "ios" => clientSetting.AppleClientId,
            "web" => clientSetting.WebClientId,
            "android" => clientSetting.GoogleClientId,
            _ => ""
        };
    }

    public string GrantType => CustomGrants.External;
}