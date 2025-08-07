using FluentValidation;

namespace Social.API.Features.Albums.MarkAsDefault;

public class MarkAlbumAsDefaultRequestValidator : AbstractValidator<MarkAlbumAsDefaultRequest>
{
    public MarkAlbumAsDefaultRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.AlbumId).NotEqual(Guid.Empty);
    }
}