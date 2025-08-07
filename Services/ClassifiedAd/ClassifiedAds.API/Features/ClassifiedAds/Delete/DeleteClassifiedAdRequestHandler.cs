using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEdits;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.Delete;

public class DeleteClassifiedAdRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IClassifiedAdEditRepository classifiedAdEditRepository,
    IDistributedCache distributedCache,
    IBus bus) : IRequestHandler<DeleteClassifiedAdRequest>
{
    public async Task Handle(DeleteClassifiedAdRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.Id);
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        classifiedAd.Delete(request.DeletedBy);
        classifiedAdRepository.Update(classifiedAd);

        await classifiedAdRepository.SaveAsync(cancellationToken);
        
        var classifiedAdEditSpecification = new GetClassifiedAdEditByClassifiedAdIdSpecification(request.Id);
        var classifiedAdEdit = classifiedAdEditRepository.Get(classifiedAdEditSpecification);
        if (classifiedAdEdit != null)
        {
            classifiedAdEdit.Delete(request.DeletedBy);
            classifiedAdEditRepository.Update(classifiedAdEdit);
            await classifiedAdEditRepository.SaveAsync(cancellationToken);
        }
        
        await distributedCache.RemoveAsync(CacheKeys.ClassifiedAdDetail(classifiedAd.ClassifiedAdNumber),
            cancellationToken);

        await bus.Publish(
            new ClassifiedAdRemovedEvent(NotificationType.ClassifiedAdRemoved, classifiedAd.ClassifiedAdId,
                classifiedAd.CustomerId), cancellationToken);
    }
}