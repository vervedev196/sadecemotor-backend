using FluentValidation;

namespace Social.API.Features.Communities.SearchMyCommunity;

public class SearchMyCommunityRequestValidator : AbstractValidator<SearchMyCommunityRequest>
{
    public SearchMyCommunityRequestValidator()
    {
        RuleFor(request => request.Keyword).NotEmpty();
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}