using FluentValidation;

namespace Social.API.Features.Albums.Create;

public class CreateAlbumRequestValidator : AbstractValidator<CreateAlbumRequest>
{
    public CreateAlbumRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MinimumLength(2).MaximumLength(100);
        RuleFor(request => request.Brand).NotEmpty().MinimumLength(2).MaximumLength(100);
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}