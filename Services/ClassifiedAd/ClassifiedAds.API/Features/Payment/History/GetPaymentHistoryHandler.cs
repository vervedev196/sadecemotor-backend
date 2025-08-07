using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace ClassifiedAds.API.Features.Payment.History;

public class GetPaymentHistoryHandler : IRequestHandler<GetPaymentHistoryRequest, PagedResponse<GetPaymentHistoryResponse>>
{
    public async Task<PagedResponse<GetPaymentHistoryResponse>> Handle(GetPaymentHistoryRequest request, CancellationToken cancellationToken)
    {
        var paymentResponse = await PaymentGrpcClient.GetAccountPaymentsAsync(request.AccountId, request.PageIndex, request.PageSize, cancellationToken);
        
        var ids = paymentResponse.AccountPayments.Select(s => Guid.Parse(s.PaymentCustomerId)).ToList();
        var accounts = await IdentityGrpcClient.GetMultipleAccountByIds(ids, cancellationToken);
        
        var response = paymentResponse.AccountPayments.Select(s => new GetPaymentHistoryResponse
        {
            Customer = accounts?.Accounts?.FirstOrDefault(f => f.AccountId == s.PaymentCustomerId)?.Email ?? "-",
            PaymentId = Guid.Parse(s.PaymentId),
            InvoiceDate = DateTime.Parse(s.InvoiceDate),
            Status = s.PaymentStatus,
            Amount = s.PaymentAmount,
            Currency = s.PaymentCurrency,
            InvoiceFileUrl = s.InvoiceUrl
        }).ToList();
        
        return new PagedResponse<GetPaymentHistoryResponse>(response, paymentResponse.TotalCount, request.PageIndex, request.PageSize);
    }
}