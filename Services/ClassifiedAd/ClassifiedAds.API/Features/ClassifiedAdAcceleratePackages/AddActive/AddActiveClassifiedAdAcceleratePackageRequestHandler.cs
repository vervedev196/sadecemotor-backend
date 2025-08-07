using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.AcceleratePackagePrices;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.AddActive;

public class AddClassifiedAdAcceleratePackageRequestHandler(
    IAcceleratePriceRepository acceleratePriceRepository,
    IClassifiedAdAcceleratePackageRepository classifiedAdAcceleratePackageRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IBus bus) : IRequestHandler<AddActiveClassifiedAdAcceleratePackageRequest>
{
    public async Task Handle(AddActiveClassifiedAdAcceleratePackageRequest request, CancellationToken cancellationToken)
    {
        var hasClassifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.ClassifiedAdId, "Category");
        var classifiedAd = classifiedAdRepository.Get(hasClassifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        var categoryId = classifiedAd.Category.ParentCategoryId ?? classifiedAd.CategoryId;

        var packagePricesSpecification =
            new GetAllAcceleratePackagePricesByCategoryIdSpecification(categoryId, "AcceleratePackage");
        var packagePrices = acceleratePriceRepository.GetAll(packagePricesSpecification).ToList();

        List<ClassifiedAdAcceleratePackage> classifiedAdAcceleratePackages = new();

        foreach (var place in request.AcceleratePlace)
        {
            var price = packagePrices.First(f => f.AcceleratePackage.AcceleratePlace == place);
            classifiedAdAcceleratePackages.Add(new ClassifiedAdAcceleratePackage(ClassifiedAdAcceleratePackageStatus.Active,
                request.ClassifiedAdId,
                price.AcceleratePackagePriceId,
                place,
                request.Period,
                request.Period == ClassifiedAdAcceleratePackagePeriod.Monthly ? price.MonthPrice : price.WeekPrice,
                request.CreatedBy));
        }

        classifiedAdAcceleratePackageRepository.AddRange(classifiedAdAcceleratePackages);

        await classifiedAdAcceleratePackageRepository.SaveAsync(cancellationToken);
                   
        await bus.Publish(new ClassifiedAdUpdatedEvent(NotificationType.ClassifiedAdUpdated, classifiedAd.ClassifiedAdId, classifiedAd.CustomerId), cancellationToken);
    }
}