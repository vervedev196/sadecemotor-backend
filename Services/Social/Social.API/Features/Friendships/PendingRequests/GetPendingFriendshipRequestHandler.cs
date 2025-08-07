using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Features.Friendships.PendingRequests;

public class GetPendingFriendshipRequestHandler(IFriendshipRepository friendshipRepository, IMapper mapper) : IRequestHandler<GetPendingFriendshipRequest, Response<List<GetPendingFriendshipResponse>>>
{
    public Task<Response<List<GetPendingFriendshipResponse>>> Handle(GetPendingFriendshipRequest request, CancellationToken cancellationToken)
    {
        var pendingFriendshipSpecification = new GetPendingFriendshipSpecification(request.AccountId);
        var pendingFriendships = friendshipRepository.GetAll(pendingFriendshipSpecification);

        var result = mapper.Map<List<GetPendingFriendshipResponse>>(pendingFriendships);
        var response = new Response<List<GetPendingFriendshipResponse>>(result);
        
        return Task.FromResult(response);
    }
}