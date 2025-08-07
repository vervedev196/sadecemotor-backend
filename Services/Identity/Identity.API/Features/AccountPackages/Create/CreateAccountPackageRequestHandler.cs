using AutoMapper;
using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.Packages;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Identity.Accounts;

namespace Identity.API.Features.AccountPackages.Create;

public class
    CreateAccountPackageRequestHandler(IPackageRepository packageRepository, IAccountPackageRepository accountPackageRepository,
        IAccountPackageFeatureRepository accountPackageFeatureUsageRepository,
        IMapper mapper, IBus bus) : IRequestHandler<CreateAccountPackageRequest, SadeceMotor.Shared.Models.Response<CreateAccountPackageResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<CreateAccountPackageResponse>> Handle(CreateAccountPackageRequest request,
        CancellationToken cancellationToken)
    {
        var packageSpecification = new GetPackageSpecification(request.PackageId, "PackageFeatures");
        var package = packageRepository.Get(packageSpecification);

        if (package == null)
        {
            throw new PackageNotFoundException(ErrorMessages.AccountPackageNotFound);
        }

        var packagePeriod = package.PackagePeriodPrices.FirstOrDefault(f => f.Period == request.PackagePeriod);
        if (packagePeriod == null)
        {
            throw new PackagePeriodNotDefinedException(ErrorMessages.PackagePeriodNotDefined);
        }

        var accountPackage = new AccountPackage(request.AccountId, request.PackageId, packagePeriod.Period,
            packagePeriod.Price, request.AccountId.ToString());
        accountPackage.SetPackageFeatures(package.PackageFeatures.Select(f => new AccountPackageFeature(f.Name, f.PackageFeatureType, f.PackageFeatureTypeKey, f.PackageFeatureTypeQuota)).ToList());
        accountPackageRepository.Add(accountPackage);
        
        await accountPackageRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new AccountUpdatedEvent(request.AccountId), cancellationToken: cancellationToken);
        
        var result = mapper.Map<CreateAccountPackageResponse>(accountPackage);
        return new SadeceMotor.Shared.Models.Response<CreateAccountPackageResponse>(result);
    }
}