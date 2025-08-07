using FluentValidation;

namespace ClassifiedAds.API.Features.Conversations.SendMessage;

public class SendMessageRequestValidator : AbstractValidator<SendMessageRequest>
{
    public SendMessageRequestValidator()
    {
        RuleFor(request => request.ConversationId).NotEqual(Guid.Empty);
        RuleFor(request => request.SenderId).NotEqual(Guid.Empty);
        RuleFor(request => request.Message).NotEmpty();
    }
}