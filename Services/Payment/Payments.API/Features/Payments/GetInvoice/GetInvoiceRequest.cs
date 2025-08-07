using MediatR;

namespace Payments.API.Features.Payments.GetInvoice;

public class GetInvoiceRequest(Guid invoiceId) : IRequest<GetInvoiceResponse>
{
    public Guid PaymentId { get; } = invoiceId;
}