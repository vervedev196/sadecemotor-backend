using FluentValidation;

namespace Social.API.Features.Events.Calendar;

public class EventCalendarRequestValidator : AbstractValidator<EventCalendarRequest>
{
    public EventCalendarRequestValidator()
    {
    }
}