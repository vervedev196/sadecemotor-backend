using FluentValidation;

namespace Social.API.Features.Albums.GetDefaultAlbum;

public class GetDefaultAlbumRequestValidator : AbstractValidator<GetDefaultAlbumRequest>
{
    public GetDefaultAlbumRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}