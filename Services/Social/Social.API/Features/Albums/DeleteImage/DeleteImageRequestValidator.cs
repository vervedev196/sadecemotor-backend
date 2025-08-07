using FluentValidation;

namespace Social.API.Features.Albums.DeleteImage;

public class DeleteAlbumImageRequestValidator : AbstractValidator<DeleteAlbumImageRequest>
{
    public DeleteAlbumImageRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.AlbumId).NotEqual(Guid.Empty);
        RuleFor(request => request.ImageId).NotEqual(Guid.Empty);
    }
}