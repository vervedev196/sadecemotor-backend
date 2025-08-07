using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdMedias;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Delete;

public class DeleteClassifiedAdMediaAcceleratePackageHandler(IClassifiedAdAcceleratePackageRepository classifiedAdAcceleratePackageRepository, IBus bus) : IRequestHandler<DeleteClassifiedAdAcceleratePackageRequest>
{
    public async Task Handle(DeleteClassifiedAdAcceleratePackageRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdAcceleratePackageSpecification = new GetClassifiedAdAcceleratePackageByPackagePriceIdIdSpecification(request.ClassifiedAdId, request.Id, "ClassifiedAd");
        var classifiedAdAcceleratePackage = classifiedAdAcceleratePackageRepository.Get(classifiedAdAcceleratePackageSpecification);

        if (classifiedAdAcceleratePackage == null)
        {
            throw new ClassifiedAdAcceleratePackageNotFoundException(ErrorMessages.ClassifiedAdAcceleratePackageNotFound);
        }

        if (classifiedAdAcceleratePackage.ClassifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        classifiedAdAcceleratePackageRepository.Remove(classifiedAdAcceleratePackage);
        await classifiedAdAcceleratePackageRepository.SaveAsync(cancellationToken);
    }
}