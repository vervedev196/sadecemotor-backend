using FluentValidation;

namespace Identity.API.Features.Accounts.DeleteProfileImage;

public class DeleteProfileImageRequestValidator : AbstractValidator<DeleteProfileImageRequest>
{
    public DeleteProfileImageRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}