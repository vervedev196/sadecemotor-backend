using FluentValidation;

namespace Social.API.Features.Events.DeleteEventImage;

public class DeleteEventImageRequestValidator : AbstractValidator<DeleteEventImageRequest>
{
    public DeleteEventImageRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
    }
}