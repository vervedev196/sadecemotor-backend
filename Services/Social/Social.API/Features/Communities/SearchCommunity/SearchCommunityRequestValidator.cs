using FluentValidation;

namespace Social.API.Features.Communities.SearchCommunity;

public class SearchCommunityRequestValidator : AbstractValidator<SearchCommunityRequest>
{
    public SearchCommunityRequestValidator()
    {
        RuleFor(request => request.Keyword).NotEmpty();
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}