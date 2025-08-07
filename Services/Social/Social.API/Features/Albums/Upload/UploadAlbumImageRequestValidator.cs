using FluentValidation;

namespace Social.API.Features.Albums.Upload;

public class UploadAlbumImageRequestValidator : AbstractValidator<UploadAlbumImageRequest>
{
    public UploadAlbumImageRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.File).NotNull();
    }
}