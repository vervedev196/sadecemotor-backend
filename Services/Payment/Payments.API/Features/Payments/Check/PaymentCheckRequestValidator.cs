using FluentValidation;

namespace Payments.API.Features.Payments.Check;

public class PaymentCheckRequestValidator : AbstractValidator<PaymentCheckRequest>
{
    public PaymentCheckRequestValidator()
    {
        RuleFor(request => request.TransactionType).IsInEnum();
        RuleFor(request => request.PaymentId).NotEqual(Guid.Empty);
    }
}