using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.AcceleratePackagePrices;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MediatR;
using Microsoft.FeatureManagement;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace ClassifiedAds.API.Features.AcceleratePackagePrices.GetByClassifiedAd;

public class GetByClassifiedAdIdRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IAcceleratePriceRepository acceleratePriceRepository,
    IMapper mapper,
    IFeatureManager featureManager) : IRequestHandler<GetByClassifiedAdIdRequest, Response<List<GetByClassifiedAdIdResponse>>>
{
    public async Task<Response<List<GetByClassifiedAdIdResponse>>> Handle(GetByClassifiedAdIdRequest request,
        CancellationToken cancellationToken)
    {
        if (await featureManager.IsEnabledAsync(FeatureConstants.EnableAcceleratePackages) == false)
        {
            return new Response<List<GetByClassifiedAdIdResponse>>();
        }

        var classifiedAdSpecification =
            new GetClassifiedAdByIdSpecification(request.ClassifiedAdId, "AdAcceleratePackages", "Category");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (request.AccountId != classifiedAd.CustomerId)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        var packagePricesSpecification =
            new GetAllAcceleratePackagePricesByCategoryIdSpecification(
                classifiedAd.Category.ParentCategoryId ?? classifiedAd.CategoryId, "AcceleratePackage");
        var packagePrices = acceleratePriceRepository.GetAll(packagePricesSpecification);
        
        if (await featureManager.IsEnabledAsync(FeatureConstants.EnableAccountPackages))
        {
            var quota = await IdentityGrpcClient.GetAccountClassifiedAdQuota(request.AccountId);

            var pendingClassifiedAdCountSpecification = new GetClassifiedAdByStatusSpecification(request.ClassifiedAdId, ClassifiedAdStatusType.PendingReview);
            var pendingClassifiedAdCount = classifiedAdRepository.Count(pendingClassifiedAdCountSpecification);
            if(pendingClassifiedAdCount > 0 ) quota.Quota -= pendingClassifiedAdCount;
            
            if ((classifiedAd.PublicationEndDate != null && classifiedAd.PublicationEndDate < DateTime.UtcNow) || quota.Quota > 0)
            {
                packagePrices = packagePrices
                    .Where(w => w.AcceleratePackage.AcceleratePlace != AcceleratePlace.ExtraClassifiedAdQuota).ToList();
            }
        }
        else
        {
            packagePrices = packagePrices
                .Where(w => w.AcceleratePackage.AcceleratePlace != AcceleratePlace.ExtraClassifiedAdQuota).ToList();
        }

        var activeAccelerateIds = classifiedAd.AdAcceleratePackages
            .Where(w => w.Status == ClassifiedAdAcceleratePackageStatus.Active && w.EndDate > DateTime.UtcNow)
            .Select(s => s.AcceleratePackagePriceId).ToList();
        packagePrices = packagePrices.Where(w => !activeAccelerateIds.Contains(w.AcceleratePackagePriceId)).ToList();

        var result =
            mapper.Map<List<GetByClassifiedAdIdResponse>>(packagePrices.OrderBy(o => o.AcceleratePackage.Order));
        foreach (var r in result)
        {
            r.Selected = classifiedAd.AdAcceleratePackages.Any(a => a.AcceleratePackagePriceId == r.Id);
        }

        return new Response<List<GetByClassifiedAdIdResponse>>(result);
    }
}