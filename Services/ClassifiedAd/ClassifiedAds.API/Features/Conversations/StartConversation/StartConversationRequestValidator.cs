using FluentValidation;

namespace ClassifiedAds.API.Features.Conversations.StartConversation;

public class StartConversationRequestValidator : AbstractValidator<StartConversationRequest>
{
    public StartConversationRequestValidator()
    {
        RuleFor(x => x.ClassifiedAdId).NotEmpty();
    }
}