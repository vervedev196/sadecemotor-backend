using FluentValidation;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAds.GetAll;

public class GetFavoriteClassifiedAdsByListIdRequestValidator : AbstractValidator<GetFavoriteClassifiedAdsByListIdRequest>
{
    public GetFavoriteClassifiedAdsByListIdRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}