using FluentValidation;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAds.Create;

public class CreateFavoriteClassifiedAdRequestValidator : AbstractValidator<CreateFavoriteClassifiedAdRequest>
{
    public CreateFavoriteClassifiedAdRequestValidator()
    {
        RuleFor(request => request.FavoriteClassifiedAdListId).NotEqual(Guid.Empty);
        RuleFor(request => request.ClassifiedAdId).NotEqual(Guid.Empty);
    }
}