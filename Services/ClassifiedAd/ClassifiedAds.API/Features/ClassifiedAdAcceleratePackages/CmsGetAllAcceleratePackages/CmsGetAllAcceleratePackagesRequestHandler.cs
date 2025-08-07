using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.AcceleratePackagePrices;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.CmsGetAllAcceleratePackages;

public class CmsGetAllAcceleratePackagesRequestHandler(
    IAcceleratePriceRepository acceleratePriceRepository,
    IMapper mapper) : IRequestHandler<CmsGetAllAcceleratePackagesRequest, Response<List<CmsGetAllAcceleratePackagesResponse>>>
{
    public Task<Response<List<CmsGetAllAcceleratePackagesResponse>>> Handle(CmsGetAllAcceleratePackagesRequest request, CancellationToken cancellationToken)
    {
        var packagePricesSpecification = new GetAllAcceleratePackagePricesSpecification("AcceleratePackage");
        var packagePrices = acceleratePriceRepository.GetAll(packagePricesSpecification);

        var groupedPackages = packagePrices
            .GroupBy(ap => ap.AcceleratePackage.Name)
            .Select(gap => new CmsGetAllAcceleratePackagesResponse
            {
                Name = gap.Key,
                Ids = gap.Select(pp => pp.AcceleratePackagePriceId).ToList()
            })
            .ToList();

        var response = new Response<List<CmsGetAllAcceleratePackagesResponse>>(groupedPackages);
        return Task.FromResult(response);
    }
}