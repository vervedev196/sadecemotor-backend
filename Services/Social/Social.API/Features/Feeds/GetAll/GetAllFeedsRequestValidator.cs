using FluentValidation;

namespace Social.API.Features.Feeds.GetAll;

public class GetAllFeedsRequestValidator : AbstractValidator<GetAllFeedsRequest>
{
    public GetAllFeedsRequestValidator()
    {
        RuleFor(request => request.PostFilterType).IsInEnum().When(request => request.PostFilterType != null);
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}