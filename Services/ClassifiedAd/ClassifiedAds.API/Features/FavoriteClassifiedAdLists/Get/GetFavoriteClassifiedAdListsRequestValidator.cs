using FluentValidation;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Get;

public class GetFavoriteClassifiedAdListsRequestValidator : AbstractValidator<GetFavoriteClassifiedAdListsRequest>
{
    public GetFavoriteClassifiedAdListsRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}