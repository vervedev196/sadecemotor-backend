using FluentValidation;

namespace Identity.API.Features.BusinessAccounts.GetById;

public class GetBusinessAccountByIdRequestValidator : AbstractValidator<GetBusinessAccountByIdRequest>
{
    public GetBusinessAccountByIdRequestValidator()
    {
        RuleFor(p => p.AccountId).NotEqual(Guid.Empty);
    }
}