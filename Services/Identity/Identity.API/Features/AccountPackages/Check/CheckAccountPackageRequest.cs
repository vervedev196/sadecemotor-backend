using Identity.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.AccountPackages.Check;

public class CheckAccountPackageRequest(Guid accountId, PackageFeatureType packageFeatureType)
    : IRequest<Response<CheckAccountPackageResponse>>
{
    public Guid AccountId { get; } = accountId;
    public PackageFeatureType PackageFeatureType { get; } = packageFeatureType;
}