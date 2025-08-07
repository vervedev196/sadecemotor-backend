using System.Security.Claims;
using ClassifiedAds.API.Constants;
using SadeceMotor.Shared.Constants;

namespace ClassifiedAds.API.Extensions;

public static class PolicyExtensions
{
    public static IServiceCollection AddPolicies(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyConstants.CanReadListing, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.ListingRead));
            options.AddPolicy(PolicyConstants.CanCreateListing, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.ListingCreate));  
            options.AddPolicy(PolicyConstants.CanUpdateListing, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.ListingUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteListing, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.ListingDelete));
            
            options.AddPolicy(PolicyConstants.CanReadMetadata, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.MetadataRead));
            options.AddPolicy(PolicyConstants.CanCreateMetadata, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.MetadataCreate));
            options.AddPolicy(PolicyConstants.CanUpdateMetadata, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.MetadataUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteMetadata, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.MetadataDelete));
            
            options.AddPolicy(PolicyConstants.CanReadDataImport, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.DataImportRead));
            options.AddPolicy(PolicyConstants.CanCreateDataImport, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.DataImportCreate));
            options.AddPolicy(PolicyConstants.CanUpdateDataImport, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.DataImportUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteDataImport, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.DataImportDelete));
            
        });

        return serviceCollection;
    }
}