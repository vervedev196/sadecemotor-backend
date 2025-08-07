using FluentValidation;

namespace Identity.API.Features.Accounts.ChangeProfileImage;

public class ChangeProfileImageRequestValidator : AbstractValidator<ChangeProfileImageRequest>
{
    public ChangeProfileImageRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEmpty();
        RuleFor(request => request.File).NotNull();
    }
}