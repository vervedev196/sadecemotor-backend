using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.GetPostById;

public class GetEventPostByIdRequest(Guid accountId, Guid eventId, Guid eventPostId) : IRequest<Response<GetEventPostByIdResponse>>
{
    public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
    public Guid EventPostId { get; } = eventPostId;
}