using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.GetAllMembers;

public class GetAllEventMembersRequest(Guid accountId, Guid eventId, int pageIndex = 1, int pageSize = 100) : IRequest<PagedResponse<GetAllEventMembersResponse>>
{
    public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}