using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.BusinessAccounts.Approve;

public class ApproveBusinessAccountRequest(Guid accountId, string modifiedBy) : LoggableRequest, IRequest
{
    public Guid AccountId { get; set; } = accountId;
    [JsonIgnore] public string ModifiedBy { get; set; } = modifiedBy;
}