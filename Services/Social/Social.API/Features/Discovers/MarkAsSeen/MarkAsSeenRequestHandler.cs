using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

namespace Social.API.Features.Discovers.MarkAsSeen;

public class MarkAsSeenRequestHandler(IBus bus) : IRequestHandler<MarkAsSeenRequest>
{
    public async Task Handle(MarkAsSeenRequest request, CancellationToken cancellationToken)
    {
        await bus.Publish(new ClassifiedAdSeenFromDiscoveryEvent(request.ClassifiedAdId), cancellationToken);
    }
}