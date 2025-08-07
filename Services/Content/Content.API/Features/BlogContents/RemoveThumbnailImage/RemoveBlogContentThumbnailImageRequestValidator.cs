using FluentValidation;

namespace Content.API.Features.BlogContents.RemoveThumbnailImage;

public class RemoveBlogContentThumbnailImageRequestValidator : AbstractValidator<RemoveBlogContentThumbnailImageRequest>
{
    public RemoveBlogContentThumbnailImageRequestValidator()
    {
        RuleFor(p => p.BlogContentId).NotEqual(Guid.Empty);
    }
}