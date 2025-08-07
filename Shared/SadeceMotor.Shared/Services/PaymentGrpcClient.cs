using Grpc.Net.Client;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Protos;

namespace SadeceMotor.Shared.Services;

public static class PaymentGrpcClient
{
    public static async Task<GetAccountPaymentsResponse> GetAccountPaymentsAsync(Guid accountId, int pageIndex, int pageSize, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(ApiConfigurationConstants.PaymentGrpcUrl);
        var service = new PaymentService.PaymentServiceClient(channel);

        var request = new GetAccountPaymentsRequest
        {
            CustomerId = accountId.ToString(),
            PageIndex = pageIndex,
            PageSize = pageSize
        };

        var response = await service.GetAccountPaymentsAsync(request, cancellationToken: cancellationToken);
        return response;
    }
}