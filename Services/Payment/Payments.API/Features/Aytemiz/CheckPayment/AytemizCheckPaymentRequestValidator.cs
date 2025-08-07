using FluentValidation;

namespace Payments.API.Features.Aytemiz.CheckPayment;

public class AytemizCheckPaymentRequestValidator : AbstractValidator<AytemizCheckPaymentRequest>
{
    public AytemizCheckPaymentRequestValidator()
    {
        RuleFor(request => request.PaymentId).NotNull();
    }
}