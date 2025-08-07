using FluentValidation;

namespace ClassifiedAds.API.Features.Conversations.Complain;

public class ConversationComplainRequestValidator : AbstractValidator<ConversationComplainRequest>
{
    public ConversationComplainRequestValidator()
    {
        RuleFor(request => request.ComplainerId).NotEqual(Guid.Empty);
        RuleFor(request => request.ConversationId).NotEqual(Guid.Empty);
    }
}