using FluentValidation;

namespace Social.API.Features.Communities.GetAll;

public class GetAllCommunitiesRequestValidator : AbstractValidator<GetAllCommunitiesRequest>
{
    public GetAllCommunitiesRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1);
    }
}