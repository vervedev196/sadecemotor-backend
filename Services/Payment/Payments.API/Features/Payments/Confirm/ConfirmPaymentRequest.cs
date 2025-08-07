using MediatR;

namespace Payments.API.Features.Payments.Confirm;

public class ConfirmPaymentRequest(string? md, string? mdStatus, string? orderId, string? transactionAmount, string? islemGuid, string? islemHash)
    : IRequest<ConfirmPaymentResponse>
{
    public string? Md { get; } = md;
    public string? MdStatus { get; } = mdStatus;
    public string? OrderId { get; } = orderId;
    public string? TransactionAmount { get; } = transactionAmount;
    public string? IslemGuid { get; } = islemGuid;
    public string? IslemHash { get; } = islemHash;
}