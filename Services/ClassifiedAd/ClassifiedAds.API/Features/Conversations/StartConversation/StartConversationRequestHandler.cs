using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.Conversations;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Conversations.StartConversation;

public class StartConversationRequestHandler(
    IConversationRepository conversationRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IMapper mapper) : IRequestHandler<StartConversationRequest, Response<StartConversationResponse>>
{
    public async Task<Response<StartConversationResponse>> Handle(StartConversationRequest request,
        CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.ClassifiedAdId);
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd is not { Status: ClassifiedAdStatusType.Active })
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        var conversationSpecification = new GetConversationByClassifiedAdIdSpecification(request.ClassifiedAdId, request.AccountId);
        var conversation = conversationRepository.Get(conversationSpecification);

        if (conversation is null)
        {
            conversation = new Conversation(request.AccountId, request.ClassifiedAdId, classifiedAd.CustomerId);
            conversationRepository.Add(conversation);
            await conversationRepository.SaveAsync(cancellationToken);
        }
        else if(conversation.DeletedForAccountIds.Contains(request.AccountId.ToString()))
        {
            conversation.MarkAsUnDeleted(request.AccountId);
            conversationRepository.Update(conversation);
            await conversationRepository.SaveAsync(cancellationToken);
        }

        var result = mapper.Map<StartConversationResponse>(conversation);
        var response = new Response<StartConversationResponse>(result);

        return response;
    }
}