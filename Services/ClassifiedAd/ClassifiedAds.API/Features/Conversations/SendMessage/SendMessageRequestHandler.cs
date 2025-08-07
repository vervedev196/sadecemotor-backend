using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Conversations;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Contracts.ClassifiedAd.Conversations;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.Conversations.SendMessage;

public class SendMessageRequestHandler(IConversationRepository conversationRepository, IMessageRepository messageRepository, IMapper mapper, IBus bus) : IRequestHandler<SendMessageRequest, SadeceMotor.Shared.Models.Response<SendMessageResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<SendMessageResponse>> Handle(SendMessageRequest request, CancellationToken cancellationToken)
    {
        var conversationSpecification = new GetConversationByIdSpecification(request.ConversationId, request.SenderId);
        var conversation = conversationRepository.Get(conversationSpecification);

        if (conversation == null)
        {
            throw new ConversationNotFoundException(ErrorMessages.ConversationNotFound);
        }

        if (conversation.DeletedForAccountIds.Any())
        {
            conversation.MarkAsUnDeleted();
        }
        
        conversation.SetModifiedDateTime();
        conversationRepository.Update(conversation);
        
        var message = new Message(request.ConversationId, request.SenderId, request.Message);
        messageRepository.Add(message);
        await messageRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<SendMessageResponse>(message);
        var response = new SadeceMotor.Shared.Models.Response<SendMessageResponse>(result);
        var receiverId = conversation.ClassifiedAdAccountId == request.SenderId ? conversation.FromId : conversation.ClassifiedAdAccountId;
        
        await bus.Publish(new ConversationMessageEvent(NotificationType.ClassifiedAdNewMessage,
            request.ConversationId, receiverId, request.SenderId, conversation.ClassifiedAdId, request.Message), cancellationToken);
        
        return response;
    }
}