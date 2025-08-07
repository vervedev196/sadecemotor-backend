using FluentValidation;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAds.Delete;

public class DeleteFavoriteClassifiedAdRequestValidator : AbstractValidator<DeleteFavoriteClassifiedAdRequest>
{
    public DeleteFavoriteClassifiedAdRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdId).NotEqual(Guid.Empty);
    }
}