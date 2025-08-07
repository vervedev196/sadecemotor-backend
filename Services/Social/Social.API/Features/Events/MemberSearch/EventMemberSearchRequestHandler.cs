using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Features.Events.MemberSearch;

public class EventMemberSearchRequestHandler(IElasticEventRepository elasticEventRepository, IFriendshipRepository friendshipRepository, IMapper mapper)
    : IRequestHandler<EventMemberSearchRequest, Response<List<EventMemberSearchResponse>>>
{
    public async Task<Response<List<EventMemberSearchResponse>>> Handle(EventMemberSearchRequest request, CancellationToken cancellationToken)
    {
        var @event = elasticEventRepository.GetById(request.EventId);
        var accounts = @event.AccountEvents.Where(account => account.Username.ToLower().Contains(request.Keyword.ToLower()) || account.FullName.ToLower().Contains(request.Keyword.ToLower())).ToList();

        var result = mapper.Map<List<EventMemberSearchResponse>>(accounts);
        foreach (var member in result)
        {
            member.FriendshipStatus = FriendshipStatus.None;
        }
        if (accounts.Count > 0 && request.AccountId != Guid.Empty)
        {
            var accountFriendsSpecification = new GetMyFriendshipSpecification(request.AccountId);
            var accountFriends = friendshipRepository.GetAll(accountFriendsSpecification).ToList();

            foreach (var accountFriend in accountFriends)
            {
                var friendId = accountFriend.FromAccountId == request.AccountId ? accountFriend.ToAccountId : accountFriend.FromAccountId;
                var member = result.Find(p => p.Id == friendId);
                if (member != null && member.Id != request.AccountId)
                {
                    member.IsMyFriend = accountFriends.Find(p => p.FromAccountId == friendId || p.ToAccountId == friendId)?.Status == FriendshipStatus.Accepted;
                    member.FriendshipStatus = accountFriends.Find(p => p.FromAccountId == friendId || p.ToAccountId == friendId)?.Status ?? FriendshipStatus.None;
                }
            }
        }
        var response = new Response<List<EventMemberSearchResponse>>(result);

        return response;
    }
}