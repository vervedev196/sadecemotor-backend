using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAdList;

public class GetAccountClassifiedAdListRequestValidator : AbstractValidator<GetAccountClassifiedAdListRequest>
{
    public GetAccountClassifiedAdListRequestValidator()
    {
        RuleFor(p => p.AccountId).NotEqual(Guid.Empty);
        RuleFor(p => p.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(p => p.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}