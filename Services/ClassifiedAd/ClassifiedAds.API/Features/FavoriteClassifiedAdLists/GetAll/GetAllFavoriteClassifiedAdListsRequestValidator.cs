using FluentValidation;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.GetAll;

public class GetAllFavoriteClassifiedAdListsRequestValidator : AbstractValidator<GetAllFavoriteClassifiedAdListsRequest>
{
    public GetAllFavoriteClassifiedAdListsRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}