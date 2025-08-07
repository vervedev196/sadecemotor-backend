using FluentValidation;

namespace Content.API.Features.BlogContents.Upload;

public class UploadImageRequestValidator : AbstractValidator<UploadImageRequest>
{
    public UploadImageRequestValidator()
    {
        RuleFor(request => request.File).NotNull();
    }
}