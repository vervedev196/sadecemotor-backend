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

namespace ClassifiedAds.API.Features.ClassifiedAds.FeedClassifiedAdElasticSearchData;

public class FeedClassifiedAdElasticSearchDataRequestHandler(IClassifiedAdRepository classifiedAdRepository, IBus bus)
    : IRequestHandler<FeedClassifiedAdElasticSearchDataRequest>
{
    public async Task Handle(FeedClassifiedAdElasticSearchDataRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdSpecification("AdAcceleratePackages");
        var classifiedAds = classifiedAdRepository.GetAll(classifiedAdSpecification);

        foreach (var ad in classifiedAds)
        {
            var accelerateKeys = ad.AdAcceleratePackages.Where(w => w.Status == ClassifiedAdAcceleratePackageStatus.Active).Select(s => s.AcceleratePlace.ToString()).ToList();    

            await bus.Publish(new ClassifiedAdEsSeedEvent(ad.ClassifiedAdId), cancellationToken);
        }
    }
}