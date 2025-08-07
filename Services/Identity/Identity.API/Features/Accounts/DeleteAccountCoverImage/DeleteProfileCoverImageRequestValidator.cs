using FluentValidation;

namespace Identity.API.Features.Accounts.DeleteAccountCoverImage;

public class DeleteAccountCoverImageRequestValidator : AbstractValidator<DeleteAccountCoverImageRequest>
{
    public DeleteAccountCoverImageRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}