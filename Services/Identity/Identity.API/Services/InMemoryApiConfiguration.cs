using Identity.API.Constants;
using IdentityServer4;
using IdentityServer4.Models;
using SadeceMotor.Shared.Constants;

namespace Identity.API.Services;

public class InMemoryApiConfiguration
{
    public static IEnumerable<ApiScope> Scopes => new[]
    {
        new ApiScope(ApiConfigurationConstants.Name, ApiConfigurationConstants.DisplayName),
        new ApiScope(IdentityServerConstants.StandardScopes.Profile, IdentityServerConstants.StandardScopes.Profile),
        new ApiScope(IdentityServerConstants.StandardScopes.OpenId, IdentityServerConstants.StandardScopes.OpenId),
    };

    public static IEnumerable<ApiResource> Resources => new[]
    {
        new ApiResource
        {
            Name = ApiConfigurationConstants.Name,
            DisplayName = ApiConfigurationConstants.DisplayName,
            UserClaims = ApiConfigurationConstants.Claims,
            Scopes =
            {
                ApiConfigurationConstants.Name,
                IdentityServerConstants.StandardScopes.Profile,
                IdentityServerConstants.StandardScopes.OpenId
            },
            Enabled = true
        }
    };

    public static IEnumerable<Client> Clients => new[]
    {
        new Client
        {
            ClientId = "client",
            AllowedGrantTypes = new[]
            {
                GrantType.ResourceOwnerPassword, 
                CustomGrants.External
            },
            ClientSecrets = { new Secret("secret".Sha256()) },
            AccessTokenType = AccessTokenType.Jwt,
            AccessTokenLifetime = (int)TimeSpan.FromDays(1).TotalSeconds,
            IdentityTokenLifetime = (int)TimeSpan.FromDays(1).TotalSeconds,
            AbsoluteRefreshTokenLifetime = (int)TimeSpan.FromDays(180).TotalSeconds,
            UpdateAccessTokenClaimsOnRefresh = true,
            SlidingRefreshTokenLifetime = 30,
            AllowOfflineAccess = true,
            RefreshTokenExpiration = TokenExpiration.Absolute,
            RefreshTokenUsage = TokenUsage.OneTimeOnly,
            AlwaysSendClientClaims = true,
            Enabled = true,
            AllowedScopes = new[]
            {
                ApiConfigurationConstants.Name,
                IdentityServerConstants.StandardScopes.OpenId,
                IdentityServerConstants.StandardScopes.Profile
            },
        },
        new Client
        {
            ClientId = "management",
            AllowedGrantTypes = new[]
            {
                GrantType.ResourceOwnerPassword, 
                CustomGrants.External
            },
            ClientSecrets = { new Secret("secret".Sha256()) },
            AccessTokenType = AccessTokenType.Jwt,
            AccessTokenLifetime = (int)TimeSpan.FromHours(1).TotalSeconds,
            IdentityTokenLifetime = (int)TimeSpan.FromHours(1).TotalSeconds,
            AbsoluteRefreshTokenLifetime = (int)TimeSpan.FromDays(1).TotalSeconds,
            UpdateAccessTokenClaimsOnRefresh = true,
            SlidingRefreshTokenLifetime = 30,
            AllowOfflineAccess = true,
            RefreshTokenExpiration = TokenExpiration.Absolute,
            RefreshTokenUsage = TokenUsage.OneTimeOnly,
            AlwaysSendClientClaims = true,
            Enabled = true,
            AllowedScopes = new[]
            {
                ApiConfigurationConstants.Name,
                IdentityServerConstants.StandardScopes.OpenId,
                IdentityServerConstants.StandardScopes.Profile
            },
        },
        new Client
        {
            ClientId = "external-api",
            AllowedGrantTypes = new[]
            {
                GrantType.ResourceOwnerPassword, 
                CustomGrants.External
            },
            ClientSecrets = { new Secret("ZTZiN2U5ZWQtNzY4".Sha256()) },
            AccessTokenType = AccessTokenType.Jwt,
            AccessTokenLifetime = (int)TimeSpan.FromDays(365).TotalSeconds,
            IdentityTokenLifetime = (int)TimeSpan.FromDays(365).TotalSeconds,
            AbsoluteRefreshTokenLifetime = (int)TimeSpan.FromDays(365).TotalSeconds,
            UpdateAccessTokenClaimsOnRefresh = true,
            SlidingRefreshTokenLifetime = 30,
            AllowOfflineAccess = true,
            RefreshTokenExpiration = TokenExpiration.Absolute,
            RefreshTokenUsage = TokenUsage.OneTimeOnly,
            AlwaysSendClientClaims = true,
            Enabled = true,
            AllowedScopes = new[]
            {
                ApiConfigurationConstants.Name,
                IdentityServerConstants.StandardScopes.OpenId,
                IdentityServerConstants.StandardScopes.Profile
            },
        },
        new Client
        {
            ClientId = "short-time",
            AllowedGrantTypes = new[]
            {
                GrantType.ResourceOwnerPassword, 
                CustomGrants.External
            },
            ClientSecrets = { new Secret("secret".Sha256()) },
            AccessTokenType = AccessTokenType.Jwt,
            AccessTokenLifetime = (int)TimeSpan.FromMinutes(2).TotalSeconds,
            IdentityTokenLifetime = (int)TimeSpan.FromMinutes(5).TotalSeconds,
            AbsoluteRefreshTokenLifetime = (int)TimeSpan.FromMinutes(5).TotalSeconds,
            UpdateAccessTokenClaimsOnRefresh = true,
            SlidingRefreshTokenLifetime = 30,
            AllowOfflineAccess = true,
            RefreshTokenExpiration = TokenExpiration.Absolute,
            RefreshTokenUsage = TokenUsage.OneTimeOnly,
            AlwaysSendClientClaims = true,
            Enabled = true,
            AllowedScopes = new[]
            {
                ApiConfigurationConstants.Name,
                IdentityServerConstants.StandardScopes.OpenId,
                IdentityServerConstants.StandardScopes.Profile
            },
        }
    };
}