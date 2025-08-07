using FluentValidation;

namespace Social.API.Features.Communities.GetComplainedCommunities;

public class GetComplainedCommunitiesRequestValidator : AbstractValidator<GetComplainedCommunitiesRequest>
{
    public GetComplainedCommunitiesRequestValidator()
    {
        RuleFor(p => p.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(p => p.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}