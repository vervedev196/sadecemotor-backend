using FluentValidation;

namespace Identity.API.Features.BusinessAccounts.Get;

public class GetBusinessAccountRequestValidator : AbstractValidator<GetBusinessAccountRequest>
{
    public GetBusinessAccountRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
    }
}