using FluentValidation;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Create;

public class CreateFavoriteClassifiedAdListRequestValidator : AbstractValidator<CreateFavoriteClassifiedAdListRequest>
{
    public CreateFavoriteClassifiedAdListRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().Length(3, 50);
    }
}