using FluentValidation;

namespace Content.API.Features.BlogContents.RemoveCoverImage;

public class RemoveBlogContentCoverImageRequestValidator : AbstractValidator<RemoveBlogContentCoverImageRequest>
{
    public RemoveBlogContentCoverImageRequestValidator()
    {
        RuleFor(p => p.BlogContentId).NotEqual(Guid.Empty);
    }
}