using FluentValidation;

namespace Social.API.Features.Albums.Delete;

public class DeleteAlbumRequestValidator : AbstractValidator<DeleteAlbumRequest>
{
    public DeleteAlbumRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.AlbumId).NotEqual(Guid.Empty);
    }
}