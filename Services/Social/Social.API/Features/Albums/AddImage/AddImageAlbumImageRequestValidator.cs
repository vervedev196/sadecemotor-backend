using FluentValidation;

namespace Social.API.Features.Albums.AddImage;

public class AddAlbumImageRequestValidator : AbstractValidator<AddAlbumImageRequest>
{
    public AddAlbumImageRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.File).NotNull();
    }
}