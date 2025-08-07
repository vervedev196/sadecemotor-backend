using System.Text;
using MediatR;
using Payments.Consumer.Services.Invoice;
using Payments.Data.Relational.Interfaces;
using Payments.Data.Relational.Specifications.Payments;

namespace Payments.API.Features.Payments.GetInvoice;

public class GetInvoiceRequestHandler(IPaymentRepository paymentRepository, IEdmInvoiceService edmInvoiceService) : IRequestHandler<GetInvoiceRequest, GetInvoiceResponse>
{
    public async Task<GetInvoiceResponse> Handle(GetInvoiceRequest request, CancellationToken cancellationToken)
    {
        var paymentSpecification = new GetPaymentByIdSpecification(request.PaymentId);
        var payment = paymentRepository.Get(paymentSpecification);
        
        if(payment.InvoiceId != null)
        {
            var invoiceResponse = await edmInvoiceService.GetInvoice(payment.InvoiceId);
            return new GetInvoiceResponse
            {
                InvoiceHtml = invoiceResponse.Length > 0 ? Encoding.Default.GetString(invoiceResponse) : null
            };
        }
        
        return new GetInvoiceResponse
        {
            InvoiceHtml = null
        };
    }
}