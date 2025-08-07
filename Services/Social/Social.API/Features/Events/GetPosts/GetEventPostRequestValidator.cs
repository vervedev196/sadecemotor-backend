using FluentValidation;

namespace Social.API.Features.Events.GetPosts;

public class GetEventPostRequestValidator : AbstractValidator<GetEventPostRequest>
{
    public GetEventPostRequestValidator()
    {
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).LessThanOrEqualTo(100).GreaterThanOrEqualTo(1);
    }
}