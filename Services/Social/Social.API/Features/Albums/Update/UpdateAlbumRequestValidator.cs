using FluentValidation;

namespace Social.API.Features.Albums.Update;

public class UpdateAlbumRequestValidator : AbstractValidator<UpdateAlbumRequest>
{
    public UpdateAlbumRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty();
        RuleFor(request => request.Brand).NotEmpty();
    }
}