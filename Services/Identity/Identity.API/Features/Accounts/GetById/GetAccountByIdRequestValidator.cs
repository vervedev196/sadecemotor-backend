using FluentValidation;

namespace Identity.API.Features.Accounts.GetById;

public class GetAccountByIdRequestValidator : AbstractValidator<GetAccountByIdRequest>
{
    public GetAccountByIdRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}