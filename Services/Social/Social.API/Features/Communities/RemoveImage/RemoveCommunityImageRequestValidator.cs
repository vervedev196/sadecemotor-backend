using FluentValidation;

namespace Social.API.Features.Communities.RemoveImage;

public class RemoveCommunityImageRequestValidator : AbstractValidator<RemoveCommunityImageRequest>
{
    public RemoveCommunityImageRequestValidator()
    {
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunityImageType).IsInEnum();
    }
}