using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.BusinessAccounts.Delete;

public class DeleteBusinessAccountRequest(Guid accountId, string reason, string deletedBy) : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid AccountId { get; set; } = accountId;
    public string? Reason { get; set; } = reason;
    [JsonIgnore] public string DeletedBy { get; set; } = deletedBy;
}