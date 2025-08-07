using FluentValidation;

namespace ClassifiedAds.API.Features.Conversations.GetMessages;

public class GetMessageByConversationIdRequestValidator : AbstractValidator<GetMessageByConversationIdRequest>
{
    public GetMessageByConversationIdRequestValidator()
    {
        RuleFor(request => request.ConversationId).NotEqual(Guid.Empty);
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}