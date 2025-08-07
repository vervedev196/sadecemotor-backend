using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.ConversationComplains;
using ClassifiedAds.Data.Relational.Specifications.Conversations;
using LinqKit;
using MediatR;

namespace ClassifiedAds.API.Features.Conversations.DeleteForOneAccount;

public class DeleteForOneAccountRequestHandler(IConversationRepository conversationRepository, IMessageRepository messageRepository)
    : IRequestHandler<DeleteForOneAccountRequest>
{
    public async Task Handle(DeleteForOneAccountRequest request, CancellationToken cancellationToken)
    {
        var conversationSpecification = new GetConversationByIdSpecification(request.ConversationId, request.AccountId, "Messages");
        var conversation = conversationRepository.Get(conversationSpecification);

        if (conversation == null)
        {
            throw new ConversationNotFoundException(ErrorMessages.ConversationNotFound);
        }
        
        conversation.MarkAsDeleted(request.AccountId);
        conversation.Messages.ForEach(f =>
        {
            f.MarkAsDeleted(request.AccountId);
            messageRepository.Update(f);
        });
        conversationRepository.Update(conversation);
        await conversationRepository.SaveAsync(cancellationToken);
    }
}