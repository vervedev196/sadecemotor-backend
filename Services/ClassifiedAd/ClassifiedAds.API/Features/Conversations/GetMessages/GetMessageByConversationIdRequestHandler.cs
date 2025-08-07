using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Conversations;
using ClassifiedAds.Data.Relational.Specifications.Messages;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Conversations.GetMessages;

public class GetMessageByConversationIdRequestHandler(IConversationRepository conversationRepository, IMessageRepository messageRepository, IMapper mapper) 
    : IRequestHandler<GetMessageByConversationIdRequest, PagedResponse<GetMessageByConversationIdResponse>>
{
    public async Task<PagedResponse<GetMessageByConversationIdResponse>> Handle(GetMessageByConversationIdRequest request, CancellationToken cancellationToken)
    {
        var hasConversationSpecification = new GetConversationByIdSpecification(request.ConversationId, request.AccountId);
        var hasConversation = conversationRepository.Any(hasConversationSpecification);

        if (!hasConversation)
        {
            throw new ConversationNotFoundException(ErrorMessages.ConversationNotFound);
        }

        var pageIndex = request.PageIndex - 1;
        var messagesSpecification = new GetMessagesByConversationIdSpecification(request.AccountId, request.ConversationId, pageIndex, request.PageSize);
        var messages = messageRepository.GetAll(messagesSpecification).ToList();
        var count = messageRepository.Count(messagesSpecification);

        messages.Where(w => w.SenderId != request.AccountId).ToList().ForEach(m =>
        {
            m.MarkAsRead();
            messageRepository.Update(m);
        });

        await messageRepository.SaveAsync(cancellationToken);
        
        var result = mapper.Map<List<GetMessageByConversationIdResponse>>(messages.OrderBy(o => o.CreatedUtc));
        var response = new PagedResponse<GetMessageByConversationIdResponse>(result, count, request.PageIndex, request.PageSize);
        
        return response;

    }
}