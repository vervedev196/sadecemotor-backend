using System.Security.Claims;
using Social.API.Constants;
using SadeceMotor.Shared.Constants;

namespace Social.API.Extensions;

public static class PolicyExtensions
{
    public static IServiceCollection AddPolicies(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyConstants.CanReadCommunity, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.CommunityRead));
            options.AddPolicy(PolicyConstants.CanCreateCommunity, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.CommunityCreate));
            options.AddPolicy(PolicyConstants.CanUpdateCommunity, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.CommunityUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteCommunity, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.CommunityDelete));
            
            options.AddPolicy(PolicyConstants.CanReadFeed, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.FeedRead));
            options.AddPolicy(PolicyConstants.CanCreateFeed, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.FeedCreate));
            options.AddPolicy(PolicyConstants.CanUpdateFeed, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.FeedUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteFeed, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.FeedDelete));
            
            options.AddPolicy(PolicyConstants.CanReadEvent, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.EventRead));
            options.AddPolicy(PolicyConstants.CanCreateEvent, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.EventCreate));
            options.AddPolicy(PolicyConstants.CanUpdateEvent, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.EventUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteEvent, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.EventDelete));
            
        });

        return serviceCollection;
    }
}