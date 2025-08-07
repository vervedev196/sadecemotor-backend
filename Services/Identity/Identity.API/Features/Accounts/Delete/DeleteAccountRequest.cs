using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.Delete;

public class DeleteAccountRequest(Guid accountId, string reason, string deletedBy) : LoggableRequest, IRequest
{
    public Guid AccountId { get; } = accountId;
    public string? Reason { get; } = reason;
    [JsonIgnore] public string DeletedBy { get; } = deletedBy;
}