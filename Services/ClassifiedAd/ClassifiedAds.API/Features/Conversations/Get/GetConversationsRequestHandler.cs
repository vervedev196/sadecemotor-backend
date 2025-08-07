using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Conversations;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace ClassifiedAds.API.Features.Conversations.Get;

public class GetConversationRequestHandler(
    IConversationRepository conversationRepository,
    IMessageRepository messageRepository,
    IMapper mapper) : IRequestHandler<GetConversationRequest, Response<GetConversationResponse>>
{
    public async Task<Response<GetConversationResponse>> Handle(GetConversationRequest request,
        CancellationToken cancellationToken)
    {
        var conversationsSpecification = new GetConversationByIdSpecification(request.ConversationId, request.AccountId);
        var conversation = conversationRepository.Get(conversationsSpecification);
        
        if(conversation == null)
        {
            throw new ConversationNotFoundException(ErrorMessages.ConversationNotFound);
        }
        
        var classifiedAds = conversationRepository.GetConversationClassifiedAds([request.ConversationId]);
        var accountId = conversation.FromId == request.AccountId ? conversation.ClassifiedAdAccountId : conversation.FromId;
        var accountsResult = await IdentityGrpcClient.GetAccountsSummary([accountId], cancellationToken);

        var result = mapper.Map<GetConversationResponse>(conversation);

        var classifiedAd = classifiedAds.Find(f => f.ClassifiedAdId == result.ClassifiedAdId);
        if (classifiedAd != null)
        {
            result.ListingImageUrl = classifiedAd.ImageUrl.ToAbsoluteUrl();
            result.ListingTitle = classifiedAd.Title;
            result.ClassifiedAdSlug = classifiedAd.Slug;
        }

        var account = accountsResult.Accounts.FirstOrDefault();
        if (account != null)
        {
            result.AccountImageUrl = account.ImageUrl.ToAbsoluteUrl();
            result.AccountUserName = account.UserName;
        }

        var response = new Response<GetConversationResponse>(result);
        return response;
    }
}