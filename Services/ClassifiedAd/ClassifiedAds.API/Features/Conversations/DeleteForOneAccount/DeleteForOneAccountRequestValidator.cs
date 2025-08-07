using FluentValidation;

namespace ClassifiedAds.API.Features.Conversations.DeleteForOneAccount;

public class DeleteForOneAccountRequestValidator : AbstractValidator<DeleteForOneAccountRequest>
{
    public DeleteForOneAccountRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.ConversationId).NotEqual(Guid.Empty);
    }
}