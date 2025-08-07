using Social.Data.Relational.Enums;

namespace Social.API.Features.Events.GetComplainedEvents;

public class GetComplainedEventsResponse
{
    public Guid Id { get; set; }
    public string Reason { get; set; }
    public DateTime ComplaintDate { get; set; }
    public Guid AccountId { get; set; }
    public string UserName { get; set; }
    public ComplainStatusType Status { get; set; }
    public GetComplainedEventsResponseEvent Event { get; set; }
}

public class GetComplainedEventsResponseEvent
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}