using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.GetLikesById;

public class GetEventLikesByEventIdRequest(Guid accountId, Guid eventId, Guid eventPostId, int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<GetEventLikesByEventIdResponse>>
{
    public Guid AccountId { get; set; } = accountId;
    public Guid EventId { get; set; } = eventId;
    public Guid EventPostId { get; set; } = eventPostId;
    public int PageIndex { get; set; } = pageIndex;
    public int PageSize { get; set; } = pageSize;
}