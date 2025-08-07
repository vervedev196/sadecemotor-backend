using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Protos;

namespace SadeceMotor.Shared.Services;

public static class ClassifiedAdGrpcClient
{
    public static async Task<GetClassifiedAdByNumberResponse> GetClassifiedAdByNumber(int classifiedAdNumber, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.ClassifiedAdGrpcUrl);
        var service = new ClassifiedAdService.ClassifiedAdServiceClient(channel);

        var request = new GetClassifiedAdByNumberRequest
        {
            ClassifiedAdNumber = classifiedAdNumber
        };

        var response = await service.GetClassifiedAdByNumberAsync(request, cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<GetLocationInfoResponse> GetLocationInfo(Guid cityId, Guid townId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.ClassifiedAdGrpcUrl);
        var service = new ClassifiedAdService.ClassifiedAdServiceClient(channel);

        var request = new GetLocationInfoRequest
        {
            CityId = cityId.ToString(),
            TownId = townId.ToString()
        };

        var response = await service.GetLocationInfoAsync(request, cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<GetAccountClassifiedAdsCollectionResponse> GetAccountClassifiedAds(Guid accountId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.ClassifiedAdGrpcUrl);
        var service = new ClassifiedAdService.ClassifiedAdServiceClient(channel);

        var request = new GetAccountClassifiedAdsRequest
        {
            AccountId = accountId.ToString()
        };

        var response = await service.GetAccountClassifiedAdsAsync(request, cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<GetAcceleratePackagesByAccountIdResponse> GetAcceleratePackagesByAccountId(Guid accountId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.ClassifiedAdGrpcUrl);
        var service = new ClassifiedAdService.ClassifiedAdServiceClient(channel);

        var request = new GetAcceleratePackagesByAccountIdRequest
        {
            AccountId = accountId.ToString()
        };

        var response = await service.GetAcceleratePackagesByAccountIdAsync(request, cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<GetAccountIdsHaveAcceleratePackageResponse> GetAccountIdsHaveAcceleratePackages(CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.ClassifiedAdGrpcUrl);
        var service = new ClassifiedAdService.ClassifiedAdServiceClient(channel);

        var response = await service.GetAccountIdsHaveAcceleratePackageAsync(new Empty(), cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<GetClassifiedAdSummaryResponse> GetClassifiedAdSummary(Guid classifiedAdId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.ClassifiedAdGrpcUrl);
        var service = new ClassifiedAdService.ClassifiedAdServiceClient(channel);

        var request = new GetClassifiedAdSummaryRequest
        {
            ClassifiedAdId = classifiedAdId.ToString()
        };

        var response = await service.GetClassifiedAdSummaryAsync(request, cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<GetAccountClassifiedAdCountResponse> GetAccountClassifiedAdCount(Guid accountId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.ClassifiedAdGrpcUrl);
        var service = new ClassifiedAdService.ClassifiedAdServiceClient(channel);

        var request = new GetAccountClassifiedAdCountRequest
        {
            AccountId = accountId.ToString()
        };

        var response = await service.GetAccountClassifiedAdCountAsync(request, cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<GetActiveClassifiedAdCountResponse> GetActiveClassifiedAdCount(List<Guid> accountIds, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.ClassifiedAdGrpcUrl);
        var service = new ClassifiedAdService.ClassifiedAdServiceClient(channel);

        var request = new GetActiveClassifiedAdCountRequest();
        request.AccountIds.AddRange(accountIds.Select(x => x.ToString()));

        var response = await service.GetActiveClassifiedAdCountAsync(request, cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<AnyComplaintByCustomersResponse> AnyComplaintByCustomers(List<Guid> accountIds, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.ClassifiedAdGrpcUrl);
        var service = new ClassifiedAdService.ClassifiedAdServiceClient(channel);

        var request = new AnyComplaintByCustomersRequest();
        request.AccountIds.AddRange(accountIds.Select(x => x.ToString()));

        var response = await service.AnyComplaintByCustomersAsync(request, cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<GetAccountsByFavoriteClassifiedAdIdResponse> GetAccountsByFavoriteClassifiedAdId(Guid classifiedAdId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.ClassifiedAdGrpcUrl);
        var service = new ClassifiedAdService.ClassifiedAdServiceClient(channel);

        var request = new GetAccountsByFavoriteClassifiedAdIdRequest
        {
            ClassifiedAdId = classifiedAdId.ToString()
        };

        var response = await service.GetAccountsByFavoriteClassifiedAdIdAsync(request, cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<GetCartInfoByClassifiedIdResponse> GetCartInfoByClassifiedId(Guid classifiedAdId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.ClassifiedAdGrpcUrl);
        var service = new ClassifiedAdService.ClassifiedAdServiceClient(channel);

        var request = new GetCartInfoByClassifiedIdRequest
        {
            ClassifiedId = classifiedAdId.ToString()
        };

        var response = await service.GetCartInfoByClassifiedIdAsync(request, cancellationToken: cancellationToken);
        return response;
    }

    public static async Task<GetClassifiedAdDashboardResponse> GetClassifiedAdDashboard(CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.ClassifiedAdGrpcUrl);
        var service = new ClassifiedAdService.ClassifiedAdServiceClient(channel);

        var request = new GetClassifiedAdDashboardRequest();
        var response = await service.GetClassifiedAdDashboardAsync(request, cancellationToken: cancellationToken);

        return response;
    }
}