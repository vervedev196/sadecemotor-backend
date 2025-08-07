using FluentValidation;

namespace Social.API.Features.Communities.GetAllWithSearch;

public class GetAllCommunitiesWithSearchRequestValidator : AbstractValidator<GetAllCommunitiesWithSearchRequest>
{
    public GetAllCommunitiesWithSearchRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}