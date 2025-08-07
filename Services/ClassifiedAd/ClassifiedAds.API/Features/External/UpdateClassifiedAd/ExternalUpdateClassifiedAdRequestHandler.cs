using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.ValueObjects;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.External.UpdateClassifiedAd;

public class ExternalUpdateClassifiedAdRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IClassifiedAdEditRepository classifiedAdEditRepository,
    IBus bus
    ) : IRequestHandler<ExternalUpdateClassifiedAdRequest>
{
    public async Task Handle(ExternalUpdateClassifiedAdRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.Id);
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);
        
        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }
        
        if (!string.IsNullOrEmpty(request.Title))
        {
            classifiedAd.UpdateTitle(request.Title, request.ModifiedBy);
        }

        if (!string.IsNullOrEmpty(request.Description))
        {
            classifiedAd.UpdateDescription(request.Description, request.ModifiedBy);
        }
        
        var oldPrice = classifiedAd.Price.Amount;
        if (request.Amount.HasValue)
        {
            classifiedAd.UpdatePrice(new Money(request.Amount.Value), request.ModifiedBy);
        }

        if (request.Status.HasValue)
        {
            classifiedAd.ChangeStatus(request.Status.Value, "External update", request.ModifiedBy);
        }
        
        classifiedAdRepository.Update(classifiedAd);
        await classifiedAdRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new ClassifiedAdEsSeedEvent(request.Id), cancellationToken);
        
        if (oldPrice != classifiedAd.Price.Amount)
        {
            await bus.Publish(
                new ClassifiedAdPriceUpdatedEvent(NotificationType.ClassifiedAdPriceChanged,
                    classifiedAd.ClassifiedAdId, classifiedAd.CustomerId, oldPrice, classifiedAd.Price.Amount,
                    classifiedAd.Price.Currency), cancellationToken);
        }
    }
}