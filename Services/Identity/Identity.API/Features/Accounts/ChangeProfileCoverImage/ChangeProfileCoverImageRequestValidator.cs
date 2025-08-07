using FluentValidation;

namespace Identity.API.Features.Accounts.ChangeProfileCoverImage;

public class ChangeProfileCoverImageRequestValidator : AbstractValidator<ChangeProfileCoverImageRequest>
{
    public ChangeProfileCoverImageRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEmpty();
        RuleFor(request => request.File).NotNull();
    }
}