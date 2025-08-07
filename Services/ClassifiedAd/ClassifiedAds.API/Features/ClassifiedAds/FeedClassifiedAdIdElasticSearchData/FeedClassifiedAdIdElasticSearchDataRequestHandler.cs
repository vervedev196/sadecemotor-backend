using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using LinqKit;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.ClassifiedAds.FeedClassifiedAdIdElasticSearchData;

public class FeedClassifiedAdIdElasticSearchDataRequestHandler(IClassifiedAdRepository classifiedAdRepository, IBus bus)
    : IRequestHandler<FeedClassifiedAdIdElasticSearchDataRequest>
{
    public async Task Handle(FeedClassifiedAdIdElasticSearchDataRequest request, CancellationToken cancellationToken)
    {
        await bus.Publish(new ClassifiedAdEsSeedEvent(request.ClassifiedAdId), cancellationToken);
    }
}