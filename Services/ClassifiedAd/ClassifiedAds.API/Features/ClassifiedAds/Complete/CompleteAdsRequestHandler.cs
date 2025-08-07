using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEdits;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.Complete;

public class CompleteAdsRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IClassifiedAdEditRepository classifiedAdEditRepository,
    IClassifiedAdAcceleratePackageRepository classifiedAdAcceleratePackageRepository,
    IBus bus) : IRequestHandler<CompleteAdsRequest>
{
    public async Task Handle(CompleteAdsRequest request, CancellationToken cancellationToken)
    {
        var classifiedSpecification = new GetClassifiedAdByIdSpecification(request.ClassifiedAdId, "Media");
        var classifiedAd = classifiedAdRepository.Get(classifiedSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        if (!classifiedAd.Media.Any(a => a.IsCover))
        {
            throw new ClassifiedAdCoverImageNotFoundException(ErrorMessages.ClassifiedAdCoverImageNotFound);
        }

        if (request.RequestType == CompleteRequestType.Create)
        {
            if (classifiedAd.Status is ClassifiedAdStatusType.Draft or ClassifiedAdStatusType.Rejected or ClassifiedAdStatusType.Ended or ClassifiedAdStatusType.PendingReview)
            {
                classifiedAd.ChangeStatus(ClassifiedAdStatusType.PendingReview, string.Empty, request.CreatedBy);
            }
            else if (classifiedAd.Status is ClassifiedAdStatusType.Passive)
            {
                classifiedAd.ChangeStatus(ClassifiedAdStatusType.PendingReview, string.Empty, request.CreatedBy);
            }
            else if (classifiedAd.Status is ClassifiedAdStatusType.Active)
            {
                //TODO: do some stuff like old and new value comparison
                classifiedAd.ChangeStatus(ClassifiedAdStatusType.Active, string.Empty, request.CreatedBy);
            }
            else
            {
                throw new ClassifiedAdStatusNotAcceptableException(ErrorMessages.ClassifiedAdStatusNotAcceptable);
            }
        }
        else if (request.RequestType == CompleteRequestType.Update)
        {
            var activeEditSpecification = new GetClassifiedAdEditByClassifiedAdIdSpecification(request.ClassifiedAdId, ClassifiedAdChangeStatusType.Draft, "ClassifiedAd", "ClassifiedAd.Metadata",
                "ClassifiedAd.Metadata.Value", "ClassifiedAdEditMedias");
            var activeEdit = classifiedAdEditRepository.Get(activeEditSpecification);

            if (activeEdit == null)
            {
                throw new ClassifiedAdEditNotFoundException(ErrorMessages.ClassifiedAdEditNotFound);
            }

            if (activeEdit.CheckEditExist())
            {
                activeEdit.UpdateStatusType(ClassifiedAdChangeStatusType.WaitingForReview);
                classifiedAdEditRepository.Update(activeEdit);
            }
            else
            {
                if (activeEdit.ChangeStatusType == ClassifiedAdChangeStatusType.Draft)
                {
                    activeEdit.UpdateStatusType(ClassifiedAdChangeStatusType.Accepted);
                    classifiedAdEditRepository.Update(activeEdit);
                }
            }
        }

        classifiedAdRepository.Update(classifiedAd);
        await classifiedAdRepository.SaveAsync(cancellationToken);

        if (request.RequestType == CompleteRequestType.Update)
        {
            await classifiedAdEditRepository.SaveAsync(cancellationToken);
        }

        await bus.Publish(new ClassifiedAdCreatedEvent(NotificationType.ClassifiedAdCreated, classifiedAd.ClassifiedAdId, classifiedAd.CustomerId), cancellationToken);
        await bus.Publish(new ClassifiedAdCompletedEvent(NotificationType.ClassifiedAdCompleted, classifiedAd.ClassifiedAdId, classifiedAd.CustomerId), cancellationToken);
    }
}