using MassTransit;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Notifications.Consumer.Consumers.NotificationSenders;

public class EmailNotificationConsumer(ILogger<EmailNotificationConsumer> logger, IEmailService emailService)
    : IConsumer<EmailNotificationEvent>
{
    public async Task Consume(ConsumeContext<EmailNotificationEvent> context)
    {
        try
        {
            var notification = context.Message;
            await emailService.SendAsync(new EmailData()
            {
                ToEmail = notification.Email,
                ToFullName = notification.Email,
                Subject = notification.Title,
                HtmlBody = notification.Body ?? "",
                DynamicFields = new Dictionary<string, string>()
            });
        }
        catch (Exception e)
        {
            logger.LogError("{@Exception}", e);
        }
    }
}

public class EmailNotificationConsumerDefinition : ConsumerDefinition<EmailNotificationConsumer>
{
    public EmailNotificationConsumerDefinition()
    {
        EndpointName = "notification_email_send";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<EmailNotificationConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}