using FluentValidation;

namespace Social.API.Features.Events.Upload;

public class UploadEventImageRequestValidator : AbstractValidator<UploadEventImageRequest>
{
    public UploadEventImageRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.File).NotNull();
    }
}