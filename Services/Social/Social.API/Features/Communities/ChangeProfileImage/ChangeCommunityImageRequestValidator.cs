using FluentValidation;

namespace Social.API.Features.Communities.ChangeProfileImage;

public class ChangeCommunityImageRequestValidator : AbstractValidator<ChangeCommunityImageRequest>
{
    public ChangeCommunityImageRequestValidator()
    {
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.ImageUrl).NotEmpty();
        RuleFor(request => request.ImageType).IsInEnum();
    }
}