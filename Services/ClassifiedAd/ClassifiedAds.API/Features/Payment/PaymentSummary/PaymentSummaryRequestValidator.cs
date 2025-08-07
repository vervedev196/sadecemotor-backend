using FluentValidation;

namespace ClassifiedAds.API.Features.Payment.PaymentSummary;

public class PaymentSummaryRequestValidator : AbstractValidator<PaymentSummaryRequest>
{
    public PaymentSummaryRequestValidator()
    {
        RuleFor(r => r.AccountId).NotEmpty();
        RuleFor(r => r.ClassifiedAdId).NotEmpty();
    }
}