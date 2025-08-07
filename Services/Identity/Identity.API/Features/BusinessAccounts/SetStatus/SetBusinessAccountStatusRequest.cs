using Identity.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.BusinessAccounts.SetStatus;

public class SetBusinessAccountStatusRequest : LoggableRequest, IRequest
{
    [JsonIgnore]
    public Guid AccountId { get; set; }
    public BusinessAccountStatus Status { get; set; }
}