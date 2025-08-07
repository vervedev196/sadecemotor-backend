using FluentValidation;

namespace Payments.API.Features.Payments.GetInvoice;

public class GetInvoiceRequestValidator : AbstractValidator<GetInvoiceRequest>
{
    public GetInvoiceRequestValidator()
    {
        RuleFor(x => x.PaymentId).NotEmpty();
    }
}