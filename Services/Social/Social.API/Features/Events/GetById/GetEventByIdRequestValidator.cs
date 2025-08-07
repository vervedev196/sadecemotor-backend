using FluentValidation;

namespace Social.API.Features.Events.GetById;

public class GetEventByIdRequestValidator : AbstractValidator<GetEventByIdRequest>
{
    public GetEventByIdRequestValidator()
    {
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
    }
}