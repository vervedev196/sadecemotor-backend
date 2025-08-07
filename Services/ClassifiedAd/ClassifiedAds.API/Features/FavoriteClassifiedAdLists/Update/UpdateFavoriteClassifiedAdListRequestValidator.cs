using FluentValidation;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Update;

public class UpdateFavoriteClassifiedAdListRequestValidator : AbstractValidator<UpdateFavoriteClassifiedAdListRequest>
{
    public UpdateFavoriteClassifiedAdListRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().Length(3, 50);
    }
}