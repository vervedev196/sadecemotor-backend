using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.GetByAccountId;

public class GetAcceleratePackagesByAccountIdRequestHandler(IClassifiedAdAcceleratePackageRepository classifiedAdAcceleratePackageRepository, IMapper mapper) : IRequestHandler<GetAcceleratePackagesByAccountIdRequest, PagedResponse<GetAcceleratePackagesByAccountIdResponse>>
{
    public Task<PagedResponse<GetAcceleratePackagesByAccountIdResponse>> Handle(GetAcceleratePackagesByAccountIdRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var specification = new GetClassifiedAdAcceleratePackagesByCustomerIdSpecification(request.AccountId, pageIndex, request.PageSize, "AcceleratePackagePrice.AcceleratePackage");
        var packages = classifiedAdAcceleratePackageRepository.GetAll(specification);
        var count = classifiedAdAcceleratePackageRepository.Count(specification);

        var result = mapper.Map<List<GetAcceleratePackagesByAccountIdResponse>>(packages);
        var response = new PagedResponse<GetAcceleratePackagesByAccountIdResponse>(result, count, request.PageIndex, request.PageSize);
        return Task.FromResult(response);
    }
}