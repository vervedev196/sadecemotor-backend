using FluentValidation;

namespace Social.API.Features.Albums.GetAll;

public class GetAllAlbumsRequestValidator : AbstractValidator<GetAllAlbumsRequest>
{
    public GetAllAlbumsRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}