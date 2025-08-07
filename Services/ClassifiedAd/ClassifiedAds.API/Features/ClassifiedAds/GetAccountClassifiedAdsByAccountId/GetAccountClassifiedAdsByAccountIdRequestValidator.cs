using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAdsByAccountId;

public class GetAccountClassifiedAdsByAccountIdRequestValidator : AbstractValidator<GetAccountClassifiedAdsByAccountIdRequest>
{
    public GetAccountClassifiedAdsByAccountIdRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
    }
}