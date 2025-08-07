using MediatR;
using Newtonsoft.Json;

namespace Management.API.Features.Audits.Create;

public class CreateAuditLogRequest(Guid accountId, string role, string email, string fullName, string action, string description) : IRequest
{
    [JsonIgnore] public string RoleName { get; set; } = role;
    [JsonIgnore] public Guid AccountId { get; set; } = accountId;
    [JsonIgnore] public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    [JsonIgnore] public string Email { get; set; } = email;
    [JsonIgnore] public string FullName { get; set; } = fullName;
    public string Action { get; set; } = action;
    public string Description { get; set; } = description;
}