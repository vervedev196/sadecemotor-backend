using FluentValidation;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Events.Create;

public class CreateEventRequestValidator : AbstractValidator<CreateEventRequest>
{
    public CreateEventRequestValidator()
    {
        RuleFor(request => request.Title).NotEmpty().MinimumLength(3).MaximumLength(100);
        RuleFor(request => request.Description).MinimumLength(10).MaximumLength(340);
        RuleFor(request => request.StartDate).NotNull();
        RuleFor(request => request.EndDate).NotNull();
        RuleFor(request => request.Location).NotEmpty().MinimumLength(5).MaximumLength(100).When(request => !request.Type.Equals(EventType.Virtual));
        RuleFor(request => request.Longitude).NotEmpty().When(request => !request.Type.Equals(EventType.Virtual));
        RuleFor(request => request.Latitude).NotEmpty().When(request => !request.Type.Equals(EventType.Virtual));
        RuleFor(request => request.ImageUrl).NotEmpty();
        RuleFor(request => request.Type).IsInEnum();
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}