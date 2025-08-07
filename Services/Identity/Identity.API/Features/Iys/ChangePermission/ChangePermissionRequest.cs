using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Iys.ChangePermission;

public class ChangePermissionRequest(Guid accountId, bool accepted) : LoggableRequest, IRequest
{
    public Guid AccountId { get; } = accountId;
    public bool Accepted { get; } = accepted;
}