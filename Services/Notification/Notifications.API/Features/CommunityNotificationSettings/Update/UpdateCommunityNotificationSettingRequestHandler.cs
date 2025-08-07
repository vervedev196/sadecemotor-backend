using MediatR;
using Notifications.API.Constants;
using Notifications.API.Exceptions;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.CommunityNotificationSettings;

namespace Notifications.API.Features.CommunityNotificationSettings.Update;

public class UpdateCommunityNotificationSettingRequestHandler(ICommunityNotificationSettingRepository communityNotificationSettingRepository) : IRequestHandler<UpdateCommunityNotificationSettingRequest>
{
    public async Task Handle(UpdateCommunityNotificationSettingRequest request, CancellationToken cancellationToken)
    {
        var communityNotificationSettingSpecification = new GetCommunityNotificationSettingByCommunityIdSpecification(request.AccountId, request.CommunityId);
        var communityNotificationSetting = communityNotificationSettingRepository.Get(communityNotificationSettingSpecification);

        if (communityNotificationSetting == null)
        {
            throw new CommunityNotificationSettingNotFoundException(ErrorMessages.CommunityNotificationSettingNotFound);
        }
        
        communityNotificationSetting.Update(request.EmailNotification, request.PushNotification, request.NotificationType);
        communityNotificationSettingRepository.Update(communityNotificationSetting);
        await communityNotificationSettingRepository.SaveAsync(cancellationToken);
    }
}