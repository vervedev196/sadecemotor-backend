using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.MemberSearch;

public class EventMemberSearchRequest(Guid accountId, Guid eventId, string keyword) : IRequest<Response<List<EventMemberSearchResponse>>>
{
    public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
    public string Keyword { get; } = keyword;
}