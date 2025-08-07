using System.Security.Claims;
using Marketplace.API.Constants;
using SadeceMotor.Shared.Constants;

namespace Marketplace.API.Extensions;

public static class PolicyExtensions
{
    public static IServiceCollection AddPolicies(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyConstants.CanReadMarketPlace,
                policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.MarketPlaceRead));
            options.AddPolicy(PolicyConstants.CanCreateMarketPlace,
                policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.MarketPlaceCreate));
            options.AddPolicy(PolicyConstants.CanUpdateMarketPlace,
                policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.MarketPlaceUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteMarketPlace,
                policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.MarketPlaceDelete));
        });

        return serviceCollection;
    }
}