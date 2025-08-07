using MassTransit;
using Notifications.Consumer.Consumers.EventNotifications;
using Notifications.Consumer.Exceptions;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.Notifications;
using SadeceMotor.Shared.Contracts.Course;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Protos;
using SadeceMotor.Shared.Services;

namespace Notifications.Consumer.Consumers.CourseNotifications;

public class OnlineCourseNotificationConsumer(INotificationRepository notificationRepository) : IConsumer<OnlineCourseUrlReady>
{
    public async Task Consume(ConsumeContext<OnlineCourseUrlReady> context)
    {
        var notificationSpecification = new GetNotificationByTypeSpecification(NotificationType.OnlineCourseUrlReady);
        var notification = notificationRepository.Get(notificationSpecification);

        if (notification == null)
        {
            throw new DatabaseException($"Notification not found while working on {typeof(LeftFromEventConsumer)}");
        }

        var account = await IdentityGrpcClient.GetAccountById(context.Message.AccountId, context.CancellationToken);

        var emailBody = EmailBodyReplacer(context, notification, account);

        await context.Publish(new EmailNotificationEvent(account.Email, notification.Name ?? "", emailBody, Data: null));
    }

    private static string? EmailBodyReplacer(ConsumeContext<OnlineCourseUrlReady> context, Notification notification, GetAccountByIdResponse account)
    {
        return notification.EmailBody?
            .Replace("{first_name}", $"{account.FirstName}")
            .Replace("{course_name}", context.Message.CourseName)
            .Replace("{course_url}", context.Message.Url);
    }
}

public class OnlineCourseNotificationConsumerDefinition : ConsumerDefinition<OnlineCourseNotificationConsumer>
{
    public OnlineCourseNotificationConsumerDefinition()
    {
        EndpointName = "online_course_url_sender";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<OnlineCourseNotificationConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}