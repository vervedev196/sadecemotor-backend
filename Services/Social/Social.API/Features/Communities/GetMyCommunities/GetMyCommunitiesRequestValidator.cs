using FluentValidation;

namespace Social.API.Features.Communities.GetMyCommunities;

public class GetMyCommunitiesRequestValidator : AbstractValidator<GetMyCommunitiesRequest>
{
    public GetMyCommunitiesRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEqual(Guid.Empty);
        RuleFor(x => x.PageIndex).GreaterThan(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}