using System.Security.Claims;
using Management.API.Constants;
using SadeceMotor.Shared.Constants;

namespace Management.API.Extensions;

public static class PolicyExtensions
{
    public static IServiceCollection AddPolicies(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyConstants.CanReadDashboard, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.DashboardRead));
        });

        return serviceCollection;
    }
}