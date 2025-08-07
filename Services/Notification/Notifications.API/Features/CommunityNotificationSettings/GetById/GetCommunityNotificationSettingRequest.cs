using MediatR;
using SadeceMotor.Shared.Models;

namespace Notifications.API.Features.CommunityNotificationSettings.GetById;

public class GetCommunityNotificationSettingRequest(Guid accountId, Guid communityId) : IRequest<Response<GetCommunityNotificationSettingResponse>>
{
    public Guid AccountId { get; } = accountId;
    public Guid CommunityId { get; } = communityId;
}