using FluentValidation;

namespace Identity.API.Features.Accounts.Delete;

public class DeleteAccountRequestValidator : AbstractValidator<DeleteAccountRequest>
{
    public DeleteAccountRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}