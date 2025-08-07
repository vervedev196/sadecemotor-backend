using Identity.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.AccountPackages.GetActivePackageByType;

public class GetActivePackageByTypeRequest(Guid accountId, PackageType packageType)
    : IRequest<Response<List<GetActivePackageByTypeResponse>>>
{
    public Guid AccountId { get; } = accountId;
    public PackageType PackageType { get; } = packageType;
}