using AutoMapper;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.AccountPackages;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.AccountPackages.Check;

public class CheckAccountPackageRequestHandler(IAccountPackageRepository accountPackageRepository, IMapper mapper)
    : IRequestHandler<CheckAccountPackageRequest, Response<CheckAccountPackageResponse>>
{
    public Task<Response<CheckAccountPackageResponse>> Handle(CheckAccountPackageRequest request,
        CancellationToken cancellationToken)
    {
        var accountPackageSpecification = new GetAccountPackageByFeatureTypeSpecification(request.AccountId, "AccountPackageFeatures", "AccountPackageFeatures.AccountPackageFeatureUsages");
        var accountPackage = accountPackageRepository.Get(accountPackageSpecification);
        
        if (accountPackage == null)
        {
            var emptyResponse =  new Response<CheckAccountPackageResponse>(new CheckAccountPackageResponse());
            return Task.FromResult(emptyResponse);
        }

        var result = mapper.Map<CheckAccountPackageResponse>(accountPackage);
        
        SetQuotaInformation(request, accountPackage, result);

        var response = new Response<CheckAccountPackageResponse>(result);

        return Task.FromResult(response);
    }

    private static void SetQuotaInformation(CheckAccountPackageRequest request, AccountPackage accountPackage,
        CheckAccountPackageResponse result)
    {
        result.FeatureType = request.PackageFeatureType;
        result.ActionTypeKeys = GetActionTypeKeys(request, accountPackage);
        
        var actionQuota = accountPackage.AccountPackageFeatures.FirstOrDefault(w => w.PackageFeatureType == request.PackageFeatureType)?.PackageFeatureTypeQuota ?? 0;
        var usage = accountPackage.AccountPackageFeatures.FirstOrDefault(f => f.PackageFeatureType == request.PackageFeatureType)?.AccountPackageFeatureUsages?.Sum(s => s.UsedAmount) ?? 0;  
        result.AvailableQuota = actionQuota - usage;
        result.TotalQuota = actionQuota;
    }

    private static List<string> GetActionTypeKeys(CheckAccountPackageRequest request, AccountPackage accountPackage)
    {
        return accountPackage.AccountPackageFeatures.Where(w => w.PackageFeatureType == request.PackageFeatureType && w.PackageFeatureTypeKey == null).Select(s => s.PackageFeatureType.ToString()).ToList();
    }
}