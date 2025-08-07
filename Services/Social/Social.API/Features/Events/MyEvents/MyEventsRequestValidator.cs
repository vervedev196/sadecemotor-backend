using FluentValidation;

namespace Social.API.Features.Events.MyEvents;

public class MyEventsRequestValidator : AbstractValidator<MyEventsRequest>
{
    public MyEventsRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}