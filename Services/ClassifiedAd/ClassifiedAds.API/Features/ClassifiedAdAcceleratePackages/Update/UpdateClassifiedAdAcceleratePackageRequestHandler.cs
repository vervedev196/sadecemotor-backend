using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.AcceleratePackagePrices;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Update;

public class UpdateClassifiedAdAcceleratePackageRequestHandler(
    IClassifiedAdAcceleratePackageRepository classifiedAdAcceleratePackageRepository,
    IAcceleratePriceRepository acceleratePriceRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IMapper mapper,
    IBus bus)
    : IRequestHandler<UpdateClassifiedAdAcceleratePackageRequest>
{
    public async Task Handle(
        UpdateClassifiedAdAcceleratePackageRequest request,
        CancellationToken cancellationToken)
    {
        var hasClassifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.ClassifiedAdId, "Category");
        var classifiedAd = classifiedAdRepository.Get(hasClassifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        var categoryId = classifiedAd.Category.ParentCategoryId ?? classifiedAd.CategoryId;

        var acceleratePackagePriceSpecification =
            new GetClassifiedAdAcceleratePackageByIdSpecification(request.ClassifiedAdId, true);
        var accelerates = classifiedAdAcceleratePackageRepository.GetAll(acceleratePackagePriceSpecification).ToList();

        var packagePricesSpecification =
            new GetAllAcceleratePackagePricesByCategoryIdSpecification(categoryId, "AcceleratePackage");
        var packagePrices = acceleratePriceRepository.GetAll(packagePricesSpecification).ToList();

        List<ClassifiedAdAcceleratePackage> classifiedAdAcceleratePackages = new();

        var newAcceleratePlaces = request.AcceleratePlace.Except(accelerates.Select(s => s.AcceleratePlace)).ToList();
        foreach (var place in newAcceleratePlaces)
        {
            var price = packagePrices.First(f => f.AcceleratePackage.AcceleratePlace == place);
            classifiedAdAcceleratePackages.Add(new ClassifiedAdAcceleratePackage(ClassifiedAdAcceleratePackageStatus.PendingPayment,
                request.ClassifiedAdId,
                price.AcceleratePackagePriceId,
                place,
                request.Period,
                request.Period == ClassifiedAdAcceleratePackagePeriod.Monthly ? price.MonthPrice : price.WeekPrice,
                request.ModifiedBy));
        }

        classifiedAdAcceleratePackageRepository.AddRange(classifiedAdAcceleratePackages);

        foreach (var accelerate in accelerates)
        {
            var prices = packagePrices.First(f => f.AcceleratePackage.AcceleratePlace == accelerate.AcceleratePlace);
            var price = request.Period == ClassifiedAdAcceleratePackagePeriod.Monthly
                ? prices.MonthPrice
                : prices.WeekPrice;
            accelerate.UpdatePeriodAndPrice(request.Period, price, request.ModifiedBy);
            classifiedAdAcceleratePackageRepository.Update(accelerate);
        }

        var deletedPlaces = accelerates.Where(w => !request.AcceleratePlace.Contains(w.AcceleratePlace)).ToList();
        classifiedAdAcceleratePackageRepository.RemoveRange(deletedPlaces);

        await classifiedAdAcceleratePackageRepository.SaveAsync(cancellationToken);

        await bus.Publish(new ClassifiedAdUpdatedEvent(NotificationType.ClassifiedAdUpdated, classifiedAd.ClassifiedAdId, classifiedAd.CustomerId), cancellationToken);
    }
}