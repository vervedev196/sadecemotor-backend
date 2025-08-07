using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.Lock;

public class AccountLockRequest(DateTime endDate) : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid AccountId { get; set; }
    public DateTime EndDate { get; } = endDate;
}