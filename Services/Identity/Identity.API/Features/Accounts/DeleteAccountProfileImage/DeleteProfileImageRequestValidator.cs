using FluentValidation;

namespace Identity.API.Features.Accounts.DeleteAccountProfileImage;

public class DeleteAccountProfileImageRequestValidator : AbstractValidator<DeleteAccountProfileImageRequest>
{
    public DeleteAccountProfileImageRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}