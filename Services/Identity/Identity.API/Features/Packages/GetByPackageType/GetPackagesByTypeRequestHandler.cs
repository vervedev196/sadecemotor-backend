using AutoMapper;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Packages;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Packages.GetByPackageType;

public class GetPackagesByTypeRequestHandler(IPackageRepository packageRepository, IMapper mapper)
    : IRequestHandler<GetPackagesByTypeRequest, Response<List<GetPackagesByTypeResponse>>>
{
    public Task<Response<List<GetPackagesByTypeResponse>>> Handle(GetPackagesByTypeRequest request,
        CancellationToken cancellationToken)
    {
        var packagesSpecification = new GetPackagesByTypeSpecification(request.PackageType, "PackageFeatures");
        var packages = packageRepository.GetAll(packagesSpecification);

        var result = mapper.Map<List<GetPackagesByTypeResponse>>(packages.OrderBy(o => o.Order).ToList());
        var response = new Response<List<GetPackagesByTypeResponse>>(result);
        return Task.FromResult(response);
    }
}