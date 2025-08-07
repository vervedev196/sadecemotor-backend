using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Friendships.Create;

public class CreateFriendshipRequest(Guid fromAccountId, Guid toAccountId) : IRequest<Response<CreateFriendshipResponse>>
{
    public Guid FromAccountId { get; } = fromAccountId;
    public Guid ToAccountId { get; } = toAccountId;
}