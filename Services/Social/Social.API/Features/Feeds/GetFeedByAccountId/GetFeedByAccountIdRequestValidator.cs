using FluentValidation;

namespace Social.API.Features.Feeds.GetFeedByAccountId;

public class GetFeedByAccountIdRequestValidator : AbstractValidator<GetFeedByAccountIdRequest>
{
    public GetFeedByAccountIdRequestValidator()
    {
        RuleFor(request => request.FilterType).IsInEnum();
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}