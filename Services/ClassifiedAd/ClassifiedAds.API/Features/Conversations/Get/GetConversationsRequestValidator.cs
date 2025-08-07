using FluentValidation;

namespace ClassifiedAds.API.Features.Conversations.Get;

public class GetConversationRequestValidator : AbstractValidator<GetConversationRequest>
{
    public GetConversationRequestValidator()
    {
        RuleFor(request => request.ConversationId).NotEqual(Guid.Empty);
    }
}