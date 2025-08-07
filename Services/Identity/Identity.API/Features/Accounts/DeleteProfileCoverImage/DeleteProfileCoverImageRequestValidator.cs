using FluentValidation;

namespace Identity.API.Features.Accounts.DeleteProfileCoverImage;

public class DeleteProfileCoverImageRequestValidator : AbstractValidator<DeleteProfileCoverImageRequest>
{
    public DeleteProfileCoverImageRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}