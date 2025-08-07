using Identity.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Packages.GetByPackageType;

public class GetPackagesByTypeRequest(PackageType packageType)
    : IRequest<Response<List<GetPackagesByTypeResponse>>>
{
    public PackageType PackageType { get; } = packageType;
}