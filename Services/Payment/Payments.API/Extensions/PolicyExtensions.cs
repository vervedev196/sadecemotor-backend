using System.Security.Claims;
using Payments.API.Constants;
using SadeceMotor.Shared.Constants;

namespace Payments.API.Extensions;

public static class PolicyExtensions
{
    public static IServiceCollection AddPolicies(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyConstants.CanReadPayment, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.PaymentRead));
            
        });

        return serviceCollection;
    }
}