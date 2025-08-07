using FluentValidation;

namespace ClassifiedAds.API.Features.Conversations.GetAll;

public class GetAllConversationsRequestValidator : AbstractValidator<GetAllConversationsRequest>
{
    public GetAllConversationsRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}