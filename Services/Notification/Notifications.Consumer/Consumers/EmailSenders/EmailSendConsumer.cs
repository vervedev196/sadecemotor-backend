using MassTransit;
using SadeceMotor.Shared.Contracts.Emails;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Notifications.Consumer.Consumers.EmailSenders;

public class EmailSendConsumer(ILogger<EmailSendConsumer> logger, IEmailService emailService)
    : IConsumer<EmailSendEvent>
{
    public async Task Consume(ConsumeContext<EmailSendEvent> context)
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

public class EmailSendConsumerDefinition : ConsumerDefinition<EmailSendConsumer>
{
    public EmailSendConsumerDefinition()
    {
        EndpointName = "email_send";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<EmailSendConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}