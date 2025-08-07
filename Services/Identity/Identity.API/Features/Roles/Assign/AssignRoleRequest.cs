using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Roles.Assign;

public class AssignRoleRequest : LoggableRequest, IRequest
{
    public Guid AccountId { get; set; }
    public Guid RoleId { get; set; }
}