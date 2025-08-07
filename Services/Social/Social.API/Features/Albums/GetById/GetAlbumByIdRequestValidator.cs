using FluentValidation;

namespace Social.API.Features.Albums.GetById;

public class GetAlbumByIdRequestValidator : AbstractValidator<GetAlbumByIdRequest>
{
    public GetAlbumByIdRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.AlbumId).NotEqual(Guid.Empty);
    }
}