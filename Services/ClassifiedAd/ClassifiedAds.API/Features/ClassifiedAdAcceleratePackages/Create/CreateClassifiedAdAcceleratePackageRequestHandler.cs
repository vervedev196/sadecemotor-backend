using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.AcceleratePackagePrices;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Create;

public class CreateClassifiedAdAcceleratePackageRequestHandler(
    IAcceleratePriceRepository gazlaPriceRepository,
    IClassifiedAdAcceleratePackageRepository classifiedAdAcceleratePackageRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IMapper mapper,
    IBus bus)
    : IRequestHandler<CreateClassifiedAdAcceleratePackageRequest, SadeceMotor.Shared.Models.Response<CreateClassifiedAdAcceleratePackageResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<CreateClassifiedAdAcceleratePackageResponse>> Handle(
        CreateClassifiedAdAcceleratePackageRequest request,
        CancellationToken cancellationToken)
    {
        var gazlaPackagePriceSpecification = new GetAcceleratePackagePriceByIdSpecification(request.AcceleratePackagePriceId, "AcceleratePackage");
        var gazlaPackagePrice = gazlaPriceRepository.Get(gazlaPackagePriceSpecification);

        if (gazlaPackagePrice == null)
        {
            throw new AcceleratePriceNotFoundException(ErrorMessages.AcceleratePriceNotFound);
        }

        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.ClassifiedAdId);
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        var price = request.Period == ClassifiedAdAcceleratePackagePeriod.Monthly
            ? gazlaPackagePrice.MonthPrice
            : gazlaPackagePrice.WeekPrice;
        var classifiedAdMediaModel = new ClassifiedAdAcceleratePackage(request.ClassifiedAdId,
            request.AcceleratePackagePriceId,
            gazlaPackagePrice.AcceleratePackage.AcceleratePlace,
            request.Period,
            price,
            request.CreatedBy);

        classifiedAdAcceleratePackageRepository.Add(classifiedAdMediaModel);
        await classifiedAdAcceleratePackageRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateClassifiedAdAcceleratePackageResponse>(classifiedAdMediaModel);
        var response = new SadeceMotor.Shared.Models.Response<CreateClassifiedAdAcceleratePackageResponse>(result);

        await bus.Publish(new ClassifiedAdUpdatedEvent(NotificationType.ClassifiedAdUpdated, classifiedAd.ClassifiedAdId, classifiedAd.CustomerId), cancellationToken);

        return response;
    }
}