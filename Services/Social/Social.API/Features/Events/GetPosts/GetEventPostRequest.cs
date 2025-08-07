using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.GetPosts;

public class GetEventPostRequest(Guid eventId, Guid accountId, int pageIndex = 1, int pageSize = 10)
    : IRequest<PagedResponse<GetEventPostResponse>>
{
    [JsonIgnore] public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}