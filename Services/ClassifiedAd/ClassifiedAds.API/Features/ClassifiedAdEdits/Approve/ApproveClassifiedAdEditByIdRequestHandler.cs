using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEdits;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdMedias;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.Metadatas;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.Approve;

public class ApproveClassifiedAdEditByIdRequestHandler(
    IBus bus,
    IClassifiedAdEditRepository classifiedAdEditRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IMetadataRepository metadataRepository,
    IClassifiedAdMediaRepository classifiedAdMediaRepository)
    : IRequestHandler<ApproveClassifiedAdEditByIdRequest>
{
    public async Task Handle(ApproveClassifiedAdEditByIdRequest request, CancellationToken cancellationToken)
    {
        if (!request.RoleName.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        var specification =
            new GetClassifiedAdEditByIdSpecification(request.ClassifiedEditId, "ClassifiedAd",
                "ClassifiedAdEditMedias");
        var record = classifiedAdEditRepository.Get(specification);

        if (record == null)
        {
            throw new ClassifiedAdEditNotFoundException(ErrorMessages.ClassifiedAdEditNotFound);
        }

        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(record.ClassifiedAdId, "Media");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        if (request.StatusType == ClassifiedAdChangeStatusType.Rejected)
        {
            record.Reject(request.ModifiedBy, request.RejectReason);
            classifiedAd.ChangeStatus(ClassifiedAdStatusType.Active, request.RejectReason, request.ModifiedBy);
            classifiedAdEditRepository.Update(record);
            classifiedAdRepository.Update(classifiedAd);
            await classifiedAdEditRepository.SaveAsync(cancellationToken);
        }

        if (request.StatusType == ClassifiedAdChangeStatusType.Accepted)
        {
            if (record.ChangeStatusType == ClassifiedAdChangeStatusType.Accepted)
            {
                throw new ClassifiedAdEditAlreadyApprovedException(ErrorMessages.ClassifiedAdEditAlreadyApproved);
            }

            var oldPrice = classifiedAd.Price.Amount;

            if (record.Data != null)
            {
                classifiedAd.Update(record.Data.Title, record.Data.Description, record.Data.CommunicationPreference,
                    record.Data.CityId.Value, record.Data.TownId.Value, record.ClassifiedAd.CategoryId,
                    request.ModifiedBy);
                classifiedAd.ChangeStatus(ClassifiedAdStatusType.Active, request.RejectReason, request.ModifiedBy);

                if (record.Data.Price != record.ClassifiedAd.Price)
                {
                    classifiedAd.UpdatePrice(record.Data.Price, request.ModifiedBy);
                }

                if (record.Data.BrandId != record.ClassifiedAd.BrandId)
                {
                    classifiedAd.ChangeBrand(record.Data.BrandId.Value, request.ModifiedBy);
                }

                if (record.Data.BrandModelId != record.ClassifiedAd.BrandModelId)
                {
                    classifiedAd.ChangeBrandModel(record.Data.BrandModelId.Value, request.ModifiedBy);
                }

                if (record.Data.ClassifiedAdMetadataEdits != null)
                {
                    var metadataSpecification = new GetMetadataByClassifiedAdIdSpecification(classifiedAd.ClassifiedAdId);
                    var metadataList = metadataRepository.GetAll(metadataSpecification).ToList();

                    if (metadataList.Count != 0)
                    {
                        metadataRepository.RemoveRange(metadataList);
                    }

                    foreach (var metadata in record.Data.ClassifiedAdMetadataEdits)
                    {
                        var data = new Metadata(classifiedAd.ClassifiedAdId, metadata.MetadataTypeId,
                            metadata.MetadataValueId, metadata.Value, metadata.FormType, request.ModifiedBy);
                        metadataRepository.Add(data);
                    }
                }
            }

            if (record.ClassifiedAdEditMedias != null)
            {
                var coverRecord = record.ClassifiedAdEditMedias.FirstOrDefault(x => x.IsCover);
                if (coverRecord != null)
                {
                    var coverMedia = classifiedAd.Media.FirstOrDefault(w => w.IsCover);
                    if (coverMedia != null)
                    {
                        coverMedia.SetIsCover(false);
                        classifiedAdMediaRepository.Update(coverMedia);
                    }
                }

                foreach (var editMedia in record.ClassifiedAdEditMedias)
                {
                    var mediaSpecification = new GetClassifiedAdMediaByIdSpecification(editMedia.ClassifiedAdMediaId);
                    var media = classifiedAdMediaRepository.Get(mediaSpecification);
                    if (media == null)
                    {
                        if (editMedia.DeletedBy != null)
                        {
                            continue;
                        }
                        var addedMedia = new ClassifiedAdMedia(record.ClassifiedAdId, editMedia.IsCover,
                            editMedia.Order, editMedia.Url, editMedia.OriginalUrl, editMedia.MediaType,
                            editMedia.CreatedBy);
                        classifiedAdMediaRepository.Add(addedMedia);
                    }
                    else
                    {
                        if (editMedia.Url != null)
                        {
                            media.UpdateMediaUrl(editMedia.Url);
                        }

                        media.Update(editMedia.IsCover, editMedia.Order, editMedia.MediaType,
                            editMedia.ModifiedBy ?? editMedia.CreatedBy, editMedia.DeletedBy);
                        classifiedAdMediaRepository.Update(media);
                    }
                }

                await classifiedAdMediaRepository.SaveAsync(cancellationToken);
            }

            record.Approve(request.ModifiedBy);
            classifiedAdEditRepository.Update(record);

            await classifiedAdRepository.SaveAsync(cancellationToken);

            if (oldPrice != classifiedAd.Price.Amount)
            {
                await bus.Publish(
                    new ClassifiedAdPriceUpdatedEvent(NotificationType.ClassifiedAdPriceChanged,
                        classifiedAd.ClassifiedAdId, classifiedAd.CustomerId, oldPrice, classifiedAd.Price.Amount,
                        classifiedAd.Price.Currency), cancellationToken);
            }

            await bus.Publish(
                new ClassifiedAdUpdatedEvent(NotificationType.ClassifiedAdUpdated, classifiedAd.ClassifiedAdId,
                    classifiedAd.CustomerId), cancellationToken);
        }
    }
}