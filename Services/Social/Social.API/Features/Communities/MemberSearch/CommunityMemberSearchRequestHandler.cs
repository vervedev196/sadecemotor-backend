using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Features.Communities.MemberSearch;

public class CommunityMemberSearchRequestHandler(IElasticCommunityRepository elasticCommunityRepository, IFriendshipRepository friendshipRepository, IMapper mapper)
    : IRequestHandler<CommunityMemberSearchRequest, Response<List<CommunityMemberSearchResponse>>>
{
    public Task<Response<List<CommunityMemberSearchResponse>>> Handle(CommunityMemberSearchRequest request, CancellationToken cancellationToken)
    {
        var community = elasticCommunityRepository.GetById(request.CommunityId);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        var accounts = community.AccountCommunity.Where(account =>
            account.UserName.ToLower().Contains(request.Keyword.ToLower()) ||
            account.AccountFullName.ToLower().Contains(request.Keyword.ToLower())
        ).ToList();

        var result = mapper.Map<List<CommunityMemberSearchResponse>>(accounts);
        foreach (var member in result)
        {
            member.FriendshipStatus = FriendshipStatus.None;
            member.IsOwner = member.Id == community.OwnerId;
        }

        if (request.AccountId != Guid.Empty)
        {
            var accountFriendsSpecification = new GetMyFriendshipSpecification(request.AccountId, FriendshipStatus.Accepted);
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

        var response = new Response<List<CommunityMemberSearchResponse>>(result);

        return Task.FromResult(response);
    }
}