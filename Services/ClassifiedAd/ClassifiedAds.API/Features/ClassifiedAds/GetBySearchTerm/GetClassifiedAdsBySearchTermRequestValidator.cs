using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetBySearchTerm;

public class GetClassifiedAdsBySearchTermRequestValidator : AbstractValidator<GetClassifiedAdsBySearchTermRequest>
{
    public GetClassifiedAdsBySearchTermRequestValidator()
    {
        RuleFor(x => x.SearchTerm).NotEmpty();
    }
}