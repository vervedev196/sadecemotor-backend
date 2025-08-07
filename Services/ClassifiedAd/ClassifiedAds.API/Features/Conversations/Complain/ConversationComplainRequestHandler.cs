using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.ConversationComplains;
using ClassifiedAds.Data.Relational.Specifications.Conversations;
using MediatR;

namespace ClassifiedAds.API.Features.Conversations.Complain;

public class ConversationComplainRequestHandler(IConversationRepository conversationRepository, IConversationComplainRepository conversationComplainRepository)
    : IRequestHandler<ConversationComplainRequest>
{
    public async Task Handle(ConversationComplainRequest request, CancellationToken cancellationToken)
    {
        var hasConversationSpecification =
            new GetConversationByIdSpecification(request.ConversationId, request.ComplainerId);
        var hasConversation = conversationRepository.Any(hasConversationSpecification);

        if (!hasConversation)
        {
            throw new ConversationNotFoundException(ErrorMessages.ConversationNotFound);
        }
        
        var hasConversationComplainSpecification = new GetConversationComplainByConversationIdSpecification(request.ConversationId, request.ComplainerId);
        var hasConversationComplain = conversationComplainRepository.Any(hasConversationComplainSpecification);

        if (hasConversationComplain)
        {
            throw new ConversationComplainAlreadyExistsException(ErrorMessages.ConversationComplainAlreadyExists);
        }

        var conversationComplain = new ConversationComplain(request.ComplainerId, request.ConversationId, request.Reason);
        conversationComplainRepository.Add(conversationComplain);
        await conversationComplainRepository.SaveAsync(cancellationToken);
    }
}