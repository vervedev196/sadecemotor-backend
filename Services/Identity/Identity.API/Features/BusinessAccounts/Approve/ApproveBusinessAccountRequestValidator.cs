using FluentValidation;

namespace Identity.API.Features.BusinessAccounts.Approve;

public class ApproveBusinessAccountRequestValidator : AbstractValidator<ApproveBusinessAccountRequest>
{
    public ApproveBusinessAccountRequestValidator()
    {
        RuleFor(p => p.AccountId).NotEqual(Guid.Empty);
    }
}