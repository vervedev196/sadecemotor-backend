using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.MarkAsPassive;

public class MarkAsPassiveRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IDistributedCache distributedCache,
    IBus bus) : IRequestHandler<MarkAsPassiveRequest>
{
    public async Task Handle(MarkAsPassiveRequest request, CancellationToken cancellationToken)
    {
        var classifiedSpecification = new GetClassifiedAdByNumberSpecification(request.ClassifiedAdNumber);
        var classifiedAd = classifiedAdRepository.Get(classifiedSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        classifiedAd.ChangeStatus(ClassifiedAdStatusType.Passive, request.Reason, request.ModifiedBy);
        classifiedAdRepository.Update(classifiedAd);
        await classifiedAdRepository.SaveAsync(cancellationToken);

        await distributedCache.RemoveAsync(CacheKeys.ClassifiedAdDetail(classifiedAd.ClassifiedAdNumber),
            cancellationToken);


        await bus.Publish(
            new ClassifiedAdUpdatedEvent(NotificationType.ClassifiedAdUpdated, classifiedAd.ClassifiedAdId,
                classifiedAd.CustomerId), cancellationToken);
    }
}