using FluentValidation;

namespace Social.API.Features.Communities.UploadImage;

public class UploadCommunityImageRequestValidator : AbstractValidator<UploadCommunityImageRequest>
{
    public UploadCommunityImageRequestValidator()
    {
        RuleFor(request => request.File).NotNull();
    }
}