using MediatR;
using Newtonsoft.Json;

namespace Identity.API.Features.AccountPackages.Delete;

public class DeleteAccountPackageRequest : IRequest
{
    [JsonIgnore]
    public Guid AccountId { get; set; }
    public Guid AccountPackageId { get; set; }
}