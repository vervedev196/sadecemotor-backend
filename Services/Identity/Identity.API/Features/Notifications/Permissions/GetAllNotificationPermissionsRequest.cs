using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Notifications.Permissions;

public class GetAllNotificationPermissionsRequest(Guid accountId) : IRequest<Response<List<GetAllNotificationPermissionsResponse>>>
{
    public Guid AccountId { get; } = accountId;
}