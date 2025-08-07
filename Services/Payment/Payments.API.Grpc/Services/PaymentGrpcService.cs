using Grpc.Core;
using Payments.Data.Relational.Specifications.Payments;
using Payments.Data.Relational.Interfaces;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Protos;

namespace Payments.API.Grpc.Services;

public class PaymentGrpcService(IPaymentRepository paymentRepository) : PaymentService.PaymentServiceBase
{
    public override Task<GetAccountPaymentsResponse> GetAccountPayments(GetAccountPaymentsRequest request, ServerCallContext context)
    {
        Guid.TryParse(request.CustomerId, out var customerId);
        var paymentsSpecification = new GetPaymentsByAccountIdSpecification(customerId, DateTime.UtcNow.AddMonths(-6), request.PageIndex - 1, request.PageSize);
        var payments = paymentRepository.GetAll(paymentsSpecification).ToList();
        var paymentsCount = paymentRepository.Count(paymentsSpecification);
        
        var response = new GetAccountPaymentsResponse
        {
            TotalCount = paymentsCount
        };
        
        payments.ForEach(f =>
        {
            response.AccountPayments.Add(new AccountPayment()
            {
                PaymentId = f.PaymentId.ToString(),
                PaymentDate = f.CreatedUtc.ToShortDateString(),
                InvoiceDate = f.CreatedUtc.ToShortDateString(),
                PaymentStatus = f.Completed ? "Completed" : "Pending",
                PaymentAmount = f.Amount.ToString("0.00##"),
                InvoiceUrl = f.InvoiceId != null ? $"{ApiConfigurationConstants.PaymentUrl}/invoice/{f.PaymentId}" : string.Empty,
                PaymentCurrency = f.Currency,
                PaymentType = f.TransactionType.ToString(),
                PaymentCustomerId = f.CustomerId.ToString()
            });
        });

        return Task.FromResult(response);
    }
}