using FluentValidation;

namespace Identity.API.Features.Aytemiz.CheckAytemizCustomer;

public class CheckAytemizCustomerRequestValidator : AbstractValidator<CheckAytemizCustomerRequest>
{
    public CheckAytemizCustomerRequestValidator()
    {
        RuleFor(p => p.AccountId).NotEqual(Guid.Empty);
    }
}