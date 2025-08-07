using MassTransit;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Enums;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.CommunityNotificationSettings;
using SadeceMotor.Shared.Contracts.Notification;

namespace Notifications.Consumer.Consumers.CommunityNotificationSettings;

public class CreateCommunityNotificationSettingsConsumer(ICommunityNotificationSettingRepository communityNotificationSettingRepository) : IConsumer<CommunityNotificationSettingsCreated>
{
    public async Task Consume(ConsumeContext<CommunityNotificationSettingsCreated> context)
    {
        var communityNotificationSettingsSpecification = new GetCommunityNotificationSettingByCommunityIdSpecification(context.Message.AccountId, context.Message.CommunityId);
        var communityNotificationSettings = communityNotificationSettingRepository.Get(communityNotificationSettingsSpecification);
        
        if (communityNotificationSettings != null)
        {
            return;
        }

        communityNotificationSettings = new CommunityNotificationSetting(context.Message.CommunityId, context.Message.AccountId, false, false, CommunityNotificationType.None);
        communityNotificationSettingRepository.Add(communityNotificationSettings);

        await communityNotificationSettingRepository.SaveAsync();
    }
}

public class CreateCommunityNotificationSettingsConsumerDefinition : ConsumerDefinition<CreateCommunityNotificationSettingsConsumer>
{
    public CreateCommunityNotificationSettingsConsumerDefinition()
    {
        EndpointName = "create_community_notification_settings";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<CreateCommunityNotificationSettingsConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}