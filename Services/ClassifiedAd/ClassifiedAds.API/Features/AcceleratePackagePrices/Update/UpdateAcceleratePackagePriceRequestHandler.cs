using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.AcceleratePackagePrices;
using MediatR;

namespace ClassifiedAds.API.Features.AcceleratePackagePrices.Update;

public class UpdateAcceleratePackagePriceRequestHandler(IAcceleratePriceRepository gazlaPriceRepository) : IRequestHandler<UpdateAcceleratePackagePriceRequest>
{
    public async Task Handle(UpdateAcceleratePackagePriceRequest request, CancellationToken cancellationToken)
    {
        var gazlaPriceSpecification = new GetAcceleratePackagePriceByIdSpecification(request.AcceleratePackagePriceId);
        var gazlaPrice = gazlaPriceRepository.Get(gazlaPriceSpecification);

        if (gazlaPrice == null)
        {
            throw new AcceleratePriceNotFoundException(ErrorMessages.AcceleratePriceNotFound);
        }

        gazlaPrice.Update(new Money(request.MonthlyPrice), new Money(request.WeeklyPrice), request.ModifiedBy);
        gazlaPriceRepository.Update(gazlaPrice);
        await gazlaPriceRepository.SaveAsync(cancellationToken);

    }
}