using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Services;

namespace ClassifiedAds.API.Features.ClassifiedAds.ChangeStatus;

public class ChangeClassifiedAdStatusRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IDistributedCache distributedCache,
    IBus bus)
    : IRequestHandler<ChangeClassifiedAdStatusRequest>
{
    public async Task Handle(ChangeClassifiedAdStatusRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.Id, "AdAcceleratePackages");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        var checkRequestStatus = request.Status != ClassifiedAdStatusType.Passive &&
                                 request.Status != ClassifiedAdStatusType.Active;
        var checkClassifiedAdStatus = classifiedAd.Status == request.Status;
        if (checkRequestStatus || checkClassifiedAdStatus)
        {
            throw new ClassifiedAdStatusCanBeActiveOrPassiveException(ErrorMessages
                .ClassifiedAdStatusCanBeActiveOrPassive);
        }

        if (request.Status == ClassifiedAdStatusType.Active &&
            classifiedAd.PublicationEndDate < DateTime.UtcNow)
        {
            var quota = await IdentityGrpcClient.GetAccountClassifiedAdQuota(request.AccountId, cancellationToken);

            if (quota.Quota <= 0)
            {
                throw new PaymentRequiredForActivateClassifiedAdException(ErrorMessages
                    .PaymentRequiredForActivatingClassifiedAd);
            }
        }

        //TODO: decrase classified ad limit
        classifiedAd.ChangeStatus(request.Status, request.Reason, request.ModifiedBy);
        classifiedAdRepository.Update(classifiedAd);
        await classifiedAdRepository.SaveAsync(cancellationToken);
        await distributedCache.RemoveAsync(CacheKeys.ClassifiedAdDetail(classifiedAd.ClassifiedAdNumber),
            cancellationToken);

        await bus.Publish(new ClassifiedAdUpdatedEvent(NotificationType.ClassifiedAdUpdated,
            classifiedAd.ClassifiedAdId,
            classifiedAd.CustomerId), cancellationToken);
    }
}