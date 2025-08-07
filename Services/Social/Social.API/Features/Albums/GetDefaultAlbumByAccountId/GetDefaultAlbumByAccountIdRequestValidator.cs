using FluentValidation;

namespace Social.API.Features.Albums.GetDefaultAlbumByAccountId;

public class GetDefaultAlbumByAccountIdRequestValidator : AbstractValidator<GetDefaultAlbumByAccountIdRequest>
{
    public GetDefaultAlbumByAccountIdRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}