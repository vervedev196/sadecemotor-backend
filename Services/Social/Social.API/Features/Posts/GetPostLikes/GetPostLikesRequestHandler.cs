using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Friendships;
using Social.Data.Relational.Specifications.Posts;

namespace Social.API.Features.Posts.GetPostLikes;

public class GetPostLikesRequestHandler(
    IFriendshipRepository friendshipRepository,
    IPostLikeRepository postLikeRepository,
    IMapper mapper)
    : IRequestHandler<GetPostLikesRequest, PagedResponse<GetPostLikesResponse>>
{
    public async Task<PagedResponse<GetPostLikesResponse>> Handle(GetPostLikesRequest request,
        CancellationToken cancellationToken)
    {
        var postLikeAccountsSpecification =
            new GetPostLikesSpecification(request.PostId, request.PageIndex - 1, request.PageSize);
        var postLikeAccounts = postLikeRepository.GetAll(postLikeAccountsSpecification).ToList();
        var count = postLikeRepository.Count(postLikeAccountsSpecification);
        var accountIds = postLikeAccounts.Select(a => a.AccountId).ToList();
        var grpcAccounts = await IdentityGrpcClient.GetMultipleAccountByIds(accountIds, cancellationToken);
        var accounts = grpcAccounts.Accounts;

        var result = mapper.Map<List<GetPostLikesResponse>>(accounts);

        foreach (var account in result)
        {
            account.LikeDate = postLikeAccounts.Find(w => w.AccountId == account.AccountId)?.LikeDate;
        }

        result.Sort((a, b) => b.LikeDate?.CompareTo(a.LikeDate) ?? 0);

        if (request.AccountId != Guid.Empty)
        {
            var accountFriendsSpecification =
                new GetMyFriendshipSpecification(request.AccountId);
            var accountFriends = friendshipRepository.GetAll(accountFriendsSpecification).ToList();

            foreach (var accountFriend in accountFriends)
            {
                var friendId = accountFriend.FromAccountId == request.AccountId
                    ? accountFriend.ToAccountId
                    : accountFriend.FromAccountId;
                var member = result.Find(p => p.AccountId == friendId);
                if (member != null && member.AccountId != request.AccountId)
                {
                    member.IsMyFriend =
                        accountFriends.Find(p => p.FromAccountId == friendId || p.ToAccountId == friendId)?.Status ==
                        FriendshipStatus.Accepted;
                    member.FriendshipStatus =
                        accountFriends.Find(p => p.FromAccountId == friendId || p.ToAccountId == friendId)?.Status ??
                        FriendshipStatus.None;
                }
            }
        }

        var response = new PagedResponse<GetPostLikesResponse>(result, count, request.PageIndex, request.PageSize);

        return response;
    }
}