using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.StatusChange;

public class ClassifiedAdStatusChangeRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IClassifiedAdAcceleratePackageRepository classifiedAdAcceleratePackageRepository,
    IDistributedCache distributedCache,
    IBus bus) : IRequestHandler<ClassifiedAdStatusChangeRequest>
{
    public async Task Handle(ClassifiedAdStatusChangeRequest request, CancellationToken cancellationToken)
    {
        var classifiedSpecification =
            new GetClassifiedAdByIdSpecification(request.ClassifiedAdId, "AdAcceleratePackages");
        var classifiedAd = classifiedAdRepository.Get(classifiedSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        if (request.Status == ClassifiedAdStatusType.Active && classifiedAd.Status == ClassifiedAdStatusType.Ended)
        {
            throw new ClassifiedAdWithEndedStatusCanNotBeActivatedException(ErrorMessages
                .ClassifiedAdWithEndedStatusCanNotBeActivated);
        }

        if (request.Status == ClassifiedAdStatusType.Rejected &&
            classifiedAd.Status != ClassifiedAdStatusType.PendingReview)
        {
            throw new OnlyPendingReviewStatusClassifiedAdCanBeRejectedException(ErrorMessages
                .OnlyPendingReviewStatusClassifiedAdCanBeRejected);
        }

        if (request.Status == ClassifiedAdStatusType.Active &&
            !(classifiedAd.Status is ClassifiedAdStatusType.PendingReview or ClassifiedAdStatusType.Passive))
        {
            throw new OnlyPassiveAndPendingReviewStatusClassifiedAdCanBeActivatedException(ErrorMessages
                .OnlyPassiveAndPendingReviewStatusClassifiedAdCanBeActivated);
        }

        if (request.Status == ClassifiedAdStatusType.Active)
        {
            // TODO : check accelerate packages
            foreach (var accelerate in classifiedAd.AdAcceleratePackages.Where(w =>
                         w.Status == ClassifiedAdAcceleratePackageStatus.PendingPayment))
            {
                accelerate.ChangeStatus(ClassifiedAdAcceleratePackageStatus.Active, request.ModifiedBy);
                classifiedAdAcceleratePackageRepository.Update(accelerate);
            }
        }

        classifiedAd.ChangeStatus(request.Status, request.Reason, request.ModifiedBy);
        classifiedAdRepository.Update(classifiedAd);
        await classifiedAdRepository.SaveAsync(cancellationToken);

        switch (request.Status)
        {
            case ClassifiedAdStatusType.Active:
                var accelerateKeys = classifiedAd.AdAcceleratePackages
                    .Where(w => w.Status == ClassifiedAdAcceleratePackageStatus.Active)
                    .Select(s => s.AcceleratePlace.ToString()).ToList();
                await bus.Publish(
                    new ClassifiedAdApprovedEvent(NotificationType.ClassifiedAdApproved, classifiedAd.ClassifiedAdId,
                        classifiedAd.CustomerId, accelerateKeys), cancellationToken);
                break;
            case ClassifiedAdStatusType.Ended:
                await bus.Publish(
                    new ClassifiedAdExpiresEvent(NotificationType.ClassifiedAdUpdated, classifiedAd.ClassifiedAdId,
                        classifiedAd.CustomerId), cancellationToken);
                break;
            case ClassifiedAdStatusType.Rejected:
                await bus.Publish(
                    new ClassifiedAdRejectedEvent(NotificationType.ClassifiedAdRejected, classifiedAd.ClassifiedAdId,
                        classifiedAd.CustomerId), cancellationToken);
                break;
            case ClassifiedAdStatusType.Deleted:
                await bus.Publish(
                    new ClassifiedAdRemovedEvent(NotificationType.ClassifiedAdRemoved, classifiedAd.ClassifiedAdId,
                        classifiedAd.CustomerId), cancellationToken);
                break;
            case ClassifiedAdStatusType.Passive:
                await bus.Publish(new ClassifiedAdRemovedEvent(NotificationType.ClassifiedAdRemoved, classifiedAd.ClassifiedAdId, classifiedAd.CustomerId), cancellationToken);
                break;
            case ClassifiedAdStatusType.Draft:
            case ClassifiedAdStatusType.PendingReview:
            case ClassifiedAdStatusType.DeletedDraft:
            default:
                break;
        }

        try
        {
            await distributedCache.RemoveAsync(CacheKeys.ClassifiedAdDetail(classifiedAd.ClassifiedAdNumber),
                cancellationToken);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

        await bus.Publish(
            new ClassifiedAdUpdatedEvent(NotificationType.ClassifiedAdUpdated, classifiedAd.ClassifiedAdId,
                classifiedAd.CustomerId), cancellationToken);
    }
}