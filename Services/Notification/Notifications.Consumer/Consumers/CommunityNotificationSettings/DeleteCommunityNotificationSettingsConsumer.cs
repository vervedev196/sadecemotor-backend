using MassTransit;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.CommunityNotificationSettings;
using SadeceMotor.Shared.Contracts.Notification;

namespace Notifications.Consumer.Consumers.CommunityNotificationSettings;

public class DeleteCommunityNotificationSettingsConsumer(ICommunityNotificationSettingRepository communityNotificationSettingRepository) : IConsumer<CommunityNotificationSettingsDeleted>
{
    public async Task Consume(ConsumeContext<CommunityNotificationSettingsDeleted> context)
    {
        var communityNotificationSettingsSpecification = new GetCommunityNotificationSettingByCommunityIdSpecification(context.Message.AccountId, context.Message.CommunityId);
        var communityNotificationSettings = communityNotificationSettingRepository.Get(communityNotificationSettingsSpecification);
        
        if (communityNotificationSettings == null)
        {
            return;
        }

        communityNotificationSettingRepository.Remove(communityNotificationSettings);
        await communityNotificationSettingRepository.SaveAsync();
    }
}

public class DeleteCommunityNotificationSettingsConsumerDefinition : ConsumerDefinition<DeleteCommunityNotificationSettingsConsumer>
{
    public DeleteCommunityNotificationSettingsConsumerDefinition()
    {
        EndpointName = "delete_community_notification_settings";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<DeleteCommunityNotificationSettingsConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}