using FluentValidation;

namespace Payments.API.Features.CMS.PaymentsList.GetBySearchAndFilter;

public class GetPaymentsBySearchAndFilterRequestValidator : AbstractValidator<GetPaymentsBySearchAndFilterRequest>
{
    public GetPaymentsBySearchAndFilterRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}