using Identity.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.AccountPackages.Create;

public class CreateAccountPackageRequest : IRequest<Response<CreateAccountPackageResponse>>
{
    [JsonIgnore]
    public Guid AccountId { get; set; }
    public Guid PackageId { get; set; }
    public PackagePeriod PackagePeriod { get; set; }
}