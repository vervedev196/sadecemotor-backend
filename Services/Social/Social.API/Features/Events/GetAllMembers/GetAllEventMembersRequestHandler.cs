using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountEvents;
using Social.Data.Relational.Specifications.Events;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Features.Events.GetAllMembers;

public class GetAllEventMembersRequestHandler(IEventRepository eventRepository, IAccountEventRepository accountEventRepository, IFriendshipRepository friendshipRepository, IMapper mapper)
    : IRequestHandler<GetAllEventMembersRequest, PagedResponse<GetAllEventMembersResponse>>
{
    public Task<PagedResponse<GetAllEventMembersResponse>> Handle(GetAllEventMembersRequest request, CancellationToken cancellationToken)
    {
        var eventSpecification = new GetEventByIdSpecification(request.EventId);
        var @event = eventRepository.Get(eventSpecification);

        if (@event == null)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        var pageIndex = request.PageIndex - 1;
        var accountEventSpecification = new GetAllAccountEventSpecification(request.EventId, pageIndex, request.PageSize);
        var accountEvents = accountEventRepository.GetAll(accountEventSpecification);
        var count = accountEventRepository.Count(accountEventSpecification);

        var result = mapper.Map<List<GetAllEventMembersResponse>>(accountEvents);
        
        foreach (var member in result)
        {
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
        
        var response = new PagedResponse<GetAllEventMembersResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}