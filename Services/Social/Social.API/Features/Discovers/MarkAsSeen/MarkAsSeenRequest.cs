using MediatR;

namespace Social.API.Features.Discovers.MarkAsSeen;

public class MarkAsSeenRequest(Guid classifiedAdId) : IRequest
{
    public Guid ClassifiedAdId { get; set; } = classifiedAdId;
}