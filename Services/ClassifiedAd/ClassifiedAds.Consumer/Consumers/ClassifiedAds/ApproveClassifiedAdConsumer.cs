using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;
using LinqKit;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class ApproveClassifiedAdConsumer(
    IBus bus, IClassifiedAdAcceleratePackageRepository classifiedAdAcceleratePackageRepository) : IConsumer<ClassifiedAdApprovedEvent>
{
    public async Task Consume(ConsumeContext<ClassifiedAdApprovedEvent> context)
    {
        var acceleratePackagesSpecification =
            new GetClassifiedAdAcceleratePackageByIdSpecification(context.Message.ClassifiedAdId, false);
        var acceleratePackages = classifiedAdAcceleratePackageRepository.GetAll(acceleratePackagesSpecification);
      
        acceleratePackages.ForEach(f =>
        {
            var startDate = DateTime.UtcNow;
            var endDate = f.Period == ClassifiedAdAcceleratePackagePeriod.Weekly
                ? DateTime.UtcNow.AddDays(7)
                : DateTime.UtcNow.AddDays(30);
            f.SetStartAndEndDate(startDate, endDate, nameof(ApproveClassifiedAdConsumer));
            classifiedAdAcceleratePackageRepository.Update(f);
        });

        await classifiedAdAcceleratePackageRepository.SaveAsync();
        
        await bus.Publish(new ClassifiedAdUpdatedEvent(context.Message.NotificationType,
            context.Message.ClassifiedAdId,
            context.Message.AccountId));
    }
}

public class ApproveClassifiedAdConsumerDefinition : ConsumerDefinition<ApproveClassifiedAdConsumer>
{
    public ApproveClassifiedAdConsumerDefinition()
    {
        EndpointName = "classified_ad_approve";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<ApproveClassifiedAdConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}