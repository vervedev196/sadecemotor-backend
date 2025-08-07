using FluentValidation;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Delete;

public class DeleteFavoriteClassifiedAdListRequestValidator : AbstractValidator<DeleteFavoriteClassifiedAdListRequest>
{
    public DeleteFavoriteClassifiedAdListRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}