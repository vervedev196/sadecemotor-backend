using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.AcceleratePackagePrices;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using MediatR;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.AcceleratePackagePrices.GetAll;

public class GetAllAcceleratePackagePricesRequestHandler(IAcceleratePriceRepository acceleratePriceRepository, IMapper mapper) : IRequestHandler<GetAllAcceleratePackagePricesRequest, Response<List<GetAllAcceleratePackagePricesResponse>>>
{
    public Task<Response<List<GetAllAcceleratePackagePricesResponse>>> Handle(GetAllAcceleratePackagePricesRequest acceleratePackagePricesRequest, CancellationToken cancellationToken)
    {
        var packagePricesSpecification = new GetAllAcceleratePackagePricesByCategoryIdSpecification(acceleratePackagePricesRequest.CategoryId, "AcceleratePackage");
        var packagePrices = acceleratePriceRepository.GetAll(packagePricesSpecification);

        var packages = packagePrices
            .Where(w => w.AcceleratePackage.AcceleratePlace != AcceleratePlace.ExtraClassifiedAdQuota)
            .OrderBy(o => o.AcceleratePackage.Order);
        var result = mapper.Map<List<GetAllAcceleratePackagePricesResponse>>(packages);
        var response = new Response<List<GetAllAcceleratePackagePricesResponse>>(result);
        
        return Task.FromResult(response);
    }
}