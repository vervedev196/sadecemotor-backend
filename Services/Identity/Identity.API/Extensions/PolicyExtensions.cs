using System.Security.Claims;
using Identity.API.Constants;
using SadeceMotor.Shared.Constants;

namespace Identity.API.Extensions;

public static class PolicyExtensions
{
    public static IServiceCollection AddPolicies(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyConstants.CanReadAccount, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AccountRead));
            options.AddPolicy(PolicyConstants.CanCreateAccount, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AccountCreate));
            options.AddPolicy(PolicyConstants.CanUpdateAccount, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AccountUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteAccount, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AccountDelete));
            
            options.AddPolicy(PolicyConstants.CanReadRole, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.RoleRead));
            options.AddPolicy(PolicyConstants.CanCreateRole, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.RoleCreate));
            options.AddPolicy(PolicyConstants.CanUpdateRole, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.RoleUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteRole, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.RoleDelete));
            
            options.AddPolicy(PolicyConstants.CanReadAppSettings, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AppSettingsRead));
            options.AddPolicy(PolicyConstants.CanUpdateAppSettings, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AppSettingsUpdate));
        });

        return serviceCollection;
    }
}