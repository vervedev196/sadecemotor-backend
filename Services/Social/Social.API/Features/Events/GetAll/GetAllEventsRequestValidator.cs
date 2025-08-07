using FluentValidation;

namespace Social.API.Features.Events.GetAll;

public class GetAllEventsRequestValidator : AbstractValidator<GetAllEventsRequest>
{
    public GetAllEventsRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}