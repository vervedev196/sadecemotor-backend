using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Conversations;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace ClassifiedAds.API.Features.Conversations.GetAll;

public class GetAllConversationsRequestHandler(
    IConversationRepository conversationRepository,
    IMessageRepository messageRepository,
    IMapper mapper) : IRequestHandler<GetAllConversationsRequest, Response<List<GetAllConversationsResponse>>>
{
    public async Task<Response<List<GetAllConversationsResponse>>> Handle(GetAllConversationsRequest request,
        CancellationToken cancellationToken)
    {
        var conversationsSpecification = new GetConversationsByAccountIdSpecification(request.AccountId);
        var conversations = conversationRepository.GetAll(conversationsSpecification).ToList();
        var conversationIds = conversations.Select(x => x.ConversationId).Distinct().ToList();
        var unreadCounts = messageRepository.GetConversationUnReadCounts(request.AccountId);
        var classifiedAds = conversationRepository.GetConversationClassifiedAds(conversationIds);
        var accountIds = conversations.Select(s => s.ClassifiedAdAccountId).Distinct().ToList();
        var fromAccountIds = conversations.Select(s => s.FromId).Distinct().ToList();
        var accounts = await IdentityGrpcClient.GetAccountsSummary(accountIds.Concat(fromAccountIds).ToList(), cancellationToken);

        var result = mapper.Map<List<GetAllConversationsResponse>>(conversations);
        result.ForEach(x =>
        {
            x.UnReadCount = unreadCounts.ContainsKey(x.Id) ? unreadCounts[x.Id] : 0;
            var classifiedAd = classifiedAds.Find(f => f.ClassifiedAdId == x.ClassifiedAdId);
            if (classifiedAd != null)
            {
                x.ListingImageUrl = classifiedAd.ImageUrl.ToAbsoluteUrl();
                x.ListingTitle = classifiedAd.Title;
            }

            var accountId = x.FromAccountId == request.AccountId ? x.ClassifiedAdAccountId : x.FromAccountId;
            var account = accounts.Accounts.ToList().Find(f => f.AccountId == accountId.ToString());
            if (account != null)
            {
                x.AccountImageUrl = account.ImageUrl.ToAbsoluteUrl();
                x.AccountUserName = account.UserName;
            }
        });

        var response = new Response<List<GetAllConversationsResponse>>(result);


        return response;
    }
}