using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.RequestEmailVerification;

public class RequestEmailVerification: LoggableRequest, IRequest
{
    [JsonIgnore]
    public Guid AccountId { get; set; }
}