using FluentValidation;

namespace Social.API.Features.Communities.Recommended;

public class RecommendedCommunityRequestValidator : AbstractValidator<RecommendedCommunityRequest>
{
    public RecommendedCommunityRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1);
    }
}