using FluentValidation;

namespace Social.API.Features.Events.GetLikesById;

public class GetEventLikesByEventIdRequestValidator : AbstractValidator<GetEventLikesByEventIdRequest>
{
    public GetEventLikesByEventIdRequestValidator()
    {
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventPostId).NotEqual(Guid.Empty);
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}