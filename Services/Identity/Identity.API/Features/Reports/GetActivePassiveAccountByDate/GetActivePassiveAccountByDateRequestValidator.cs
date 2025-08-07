using FluentValidation;

namespace Identity.API.Features.Reports.GetActivePassiveAccountByDate;

public class GetActivePassiveAccountByDateRequestValidator : AbstractValidator<GetActivePassiveAccountByDateRequest>
{
    public GetActivePassiveAccountByDateRequestValidator()
    {
        RuleFor(p => p.StartDate).NotNull().NotEmpty();
        RuleFor(p => p.EndDate).NotNull().NotEmpty();
    }
}