using FluentValidation;

namespace Identity.API.Features.BusinessAccounts.Delete;

public class DeleteBusinessAccountRequestValidator : AbstractValidator<DeleteBusinessAccountRequest>
{
    public DeleteBusinessAccountRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}