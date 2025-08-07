using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.EventPosts;
using Social.Data.Relational.Specifications.Events;
using Social.Data.Relational.Specifications.Friendships;
using Social.Data.Relational.Specifications.PostLikes;

namespace Social.API.Features.Events.GetLikesById;

public class GetEventLikesByEventIdRequestHandler(
    IEventRepository eventRepository,
    IEventPostRepository eventPostRepository,
    IFriendshipRepository friendshipRepository,
    IPostLikeRepository postLikeRepository,
    IMapper mapper)
    : IRequestHandler<GetEventLikesByEventIdRequest, PagedResponse<GetEventLikesByEventIdResponse>>
{
    public async Task<PagedResponse<GetEventLikesByEventIdResponse>> Handle(GetEventLikesByEventIdRequest request, CancellationToken cancellationToken)
    {
        var eventSpecification = new GetEventByIdSpecification(request.EventId);
        var @event = eventRepository.Get(eventSpecification);

        if (@event == null)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        var eventPostSpecification = new GetEventPostByIdSpecification(request.EventPostId, "PostLikes");
        var eventPost = eventPostRepository.Get(eventPostSpecification);

        if (eventPost == null || eventPost.EventId != @event.EventId)
        {
            throw new EventPostNotFoundException(ErrorMessages.EventPostNotFound);
        }

        var pageIndex = request.PageIndex - 1;
        var postLikesSpecification = new GetEventPostLikeByEventPostIdSpecification(request.EventPostId, pageIndex, request.PageSize);
        var postLikes = postLikeRepository.GetAll(postLikesSpecification);
        var count = postLikeRepository.Count(postLikesSpecification);

        var result = mapper.Map<List<GetEventLikesByEventIdResponse>>(postLikes);
        foreach (var member in result)
        {
            member.FriendshipStatus = FriendshipStatus.None;
        }

        if (eventPost.PostLikes.Any())
        {
            if (request.AccountId != Guid.Empty)
            {
                var accountFriendsSpecification = new GetMyFriendshipSpecification(request.AccountId);
                var accountFriends = friendshipRepository.GetAll(accountFriendsSpecification).ToList();


                foreach (var eventPostPostLike in eventPost.PostLikes)
                {
                    var member = result.Find(p => p.AccountId == eventPostPostLike.AccountId);
                    if (member != null)
                    {
                        member.IsMyFriend = accountFriends.Find(p => p.FromAccountId == eventPostPostLike.AccountId || p.ToAccountId == eventPostPostLike.AccountId)?.Status ==
                                            FriendshipStatus.Accepted;
                        member.FriendshipStatus = accountFriends.Find(p => p.FromAccountId == eventPostPostLike.AccountId || p.ToAccountId == eventPostPostLike.AccountId)?.Status ??
                                                  FriendshipStatus.None;
                    }
                }
            }
        }

        var accounts = await IdentityGrpcClient.GetMultipleAccountByIds(eventPost.PostLikes.Select(p => p.AccountId).ToList(), cancellationToken);
        if (accounts.Accounts != null)
        {
            foreach (var account in accounts.Accounts)
            {
                var member = result.FirstOrDefault(p => p.AccountId == Guid.Parse(account.AccountId));
                if (member != null)
                {
                    member.UserName = account.UserName;
                    member.AccountFullName = $"{account.FirstName} {account.LastName}";
                    member.ProfilePictureUrl = account.ProfileImageUrl.ToAbsoluteUrl();
                }
            }
        }
        
        var response = new PagedResponse<GetEventLikesByEventIdResponse>(result, count, request.PageIndex, request.PageSize);
        return response;
    }
}