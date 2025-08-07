using FluentValidation;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.BlogContents.UploadFile;

public class UploadFileRequestValidator : AbstractValidator<UploadFileRequest>
{
    public UploadFileRequestValidator()
    {
        RuleFor(request => request.File)
            .Must(request => request.FileIsImage())
            .When(request => request.File != null)
            .WithMessage("Lütfen png, jpg, jpeg, gif, veya webp formatında görsel yükleyiniz.");
    }
}