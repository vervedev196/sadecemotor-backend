using Grpc.Net.Client;
using LinqKit;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Protos;

namespace SadeceMotor.Shared.Services;

public static class IdentityGrpcClient
{
    public static async Task<GetAccountsBySearchResponse> GetAccountsBySearch(string searchKey, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.IdentityGrpcUrl);
        var service = new IdentityService.IdentityServiceClient(channel);

        var request = new GetAccountsBySearchRequest
        {
            SearchKey = searchKey
        };

        var response = await service.GetAccountsBySearchAsync(request, cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<GetAccountByIdResponse> GetAccountById(Guid accountId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.IdentityGrpcUrl);
        var service = new IdentityService.IdentityServiceClient(channel);

        var request = new GetAccountByIdRequest
        {
            AccountId = accountId.ToString()
        };

        var response = await service.GetAccountByIdAsync(request, cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<GetAccountClassifiedAdQuotaResponse> GetAccountClassifiedAdQuota(Guid accountId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.IdentityGrpcUrl);
        var service = new IdentityService.IdentityServiceClient(channel);

        var request = new GetAccountClassifiedAdQuotaRequest
        {
            AccountId = accountId.ToString()
        };
        var response = await service.GetClassifiedAdQuotaAsync(request, cancellationToken: cancellationToken);

        return response;
    }

    public static async Task<GetIdentityDashboardResponse> GetIdentityDashboard(CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.IdentityGrpcUrl);
        var service = new IdentityService.IdentityServiceClient(channel);

        var request = new GetIdentityDashboardRequest();
        var response = await service.GetIdentityDashboardAsync(request, cancellationToken: cancellationToken);

        return response;
    }

    public static async Task<GetAccountsSummaryResponse> GetAccountsSummary(List<Guid> accountIds, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.IdentityGrpcUrl);
        var service = new IdentityService.IdentityServiceClient(channel);

        var request = new GetAccountsSummaryRequest();
        accountIds.Select(accountId => accountId.ToString()).ForEach(f => request.AccountIds.Add(f));
        var response = await service.GetAccountsSummaryAsync(request, cancellationToken: cancellationToken);

        return response;
    }

    public static async Task<GetAccountsSummaryByEmailResponse> GetAccountsSummaryByEmail(string email, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.IdentityGrpcUrl);
        var service = new IdentityService.IdentityServiceClient(channel);

        var request = new GetAccountsSummaryByEmailRequest();
        request.AccountEmail = email;
        var response = await service.GetAccountsSummaryByEmailAsync(request, cancellationToken: cancellationToken);

        return response;
    }

    public static async Task<GetAccountsSummaryByEmailOrAccountResponse> GetAccountsSummaryByEmailOrAccount(string? accountSearch, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.IdentityGrpcUrl);
        var service = new IdentityService.IdentityServiceClient(channel);

        var request = new GetAccountsSummaryByEmailOrAccountRequest();
        request.SearchText = accountSearch;
        var response = await service.GetAccountsSummaryByEmailOrAccountAsync(request, cancellationToken: cancellationToken);

        return response;
    }

    public static async Task<GetMultipleAccountByIdsResponse> GetMultipleAccountByIds(List<Guid> accountIds, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.IdentityGrpcUrl);
        var service = new IdentityService.IdentityServiceClient(channel);

        var request = new GetMultipleAccountByIdsRequest();
        accountIds.Select(accountId => accountId.ToString()).ForEach(f => request.AccountIds.Add(f));
        var response = await service.GetMultipleAccountByIdsAsync(request, cancellationToken: cancellationToken);

        return response;
    }

    public static async Task<GetPaymentCartInfoForAccountPackageResponse> GetPaymentCartInfoForAccountPackage(Guid accountId, Guid accountPackageId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.IdentityGrpcUrl);
        var service = new IdentityService.IdentityServiceClient(channel);

        var request = new GetPaymentCartInfoForAccountPackageRequest
        {
            AccountId = accountId.ToString(),
            AccountPackageId = accountPackageId.ToString()
        };

        var response = await service.GetPaymentCartInfoForAccountPackageAsync(request, cancellationToken: cancellationToken);

        return response;
    }

    public static async Task<GetAccountDetailByIdResponse> GetAccountDetailById(Guid accountId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.IdentityGrpcUrl);
        var service = new IdentityService.IdentityServiceClient(channel);

        var request = new GetAccountDetailByIdRequest
        {
            AccountId = accountId.ToString()
        };

        var response = await service.GetAccountDetailByIdAsync(request, cancellationToken: cancellationToken);
        return response;
    }
    
    public static async Task<GetAccountAttributesResponse> GetAccountAttributes(Guid accountId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.IdentityGrpcUrl);
        var service = new IdentityService.IdentityServiceClient(channel);

        var request = new GetAccountAttributesById
        {
            AccountId = accountId.ToString()
        };

        var response = await service.GetAccountAttributesAsync(request, cancellationToken: cancellationToken);
        return response;
    }
}