using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.Communities;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Features.Communities.GetAllMembers;

public class GetAllCommunityMembersRequestHandler(
    ICommunityRepository communityRepository,
    IAccountCommunityRepository accountCommunityRepository,
    IFriendshipRepository friendshipRepository,
    IMapper mapper)
    : IRequestHandler<GetAllCommunityMembersRequest, PagedResponse<GetAllCommunityMembersResponse>>
{
    public Task<PagedResponse<GetAllCommunityMembersResponse>> Handle(GetAllCommunityMembersRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        var pageIndex = request.PageIndex - 1;
        var membersSpecification = new GetAllCommunityAccountsSpecification(request.CommunityId, CommunityAcceptanceType.Accepted, pageIndex, request.PageSize);
        var members = accountCommunityRepository.GetAll(membersSpecification);
        var count = accountCommunityRepository.Count(membersSpecification);

        var result = mapper.Map<List<GetAllCommunityMembersResponse>>(members);
        foreach (var member in result)
        {
            member.IsOwner = member.AccountId == community.OwnerId;
            member.FriendshipStatus = FriendshipStatus.None;
        }

        if (count > 0 && request.AccountId != Guid.Empty)
        {
            var accountFriendsSpecification = new GetMyFriendshipSpecification(request.AccountId);
            var accountFriends = friendshipRepository.GetAll(accountFriendsSpecification).ToList();

            foreach (var accountFriend in accountFriends)
            {
                var friendId = accountFriend.FromAccountId == request.AccountId ? accountFriend.ToAccountId : accountFriend.FromAccountId;
                var member = result.Find(p => p.AccountId == friendId);
                if (member != null && member.AccountId != request.AccountId)
                {
                    member.IsMyFriend = accountFriends.Find(p => p.FromAccountId == friendId || p.ToAccountId == friendId)?.Status == FriendshipStatus.Accepted;
                    member.FriendshipStatus = accountFriends.Find(p => p.FromAccountId == friendId || p.ToAccountId == friendId)?.Status ?? FriendshipStatus.None;
                }
            }
        }

        var response = new PagedResponse<GetAllCommunityMembersResponse>(result, count, request.PageIndex, request.PageSize);
        return Task.FromResult(response);
    }
}