using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;
using LinqKit;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Contracts.Payment;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class ClassifiedAdPaymentCompletedConsumer(IClassifiedAdAcceleratePackageRepository classifiedAdAcceleratePackageRepository,
 IBus bus) : IConsumer<PaymentCompletedEvent>
{
    public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
    {
        if (context.Message.TransactionType != TransactionType.Listing || context.Message.ModuleSubItemIds is { Count: 0 }) return;
        
        var acceleratePackagesSpecification =
            new GetClassifiedAdAcceleratePackageByIdSpecification(context.Message.ModuleItemId, false);
        var acceleratePackages = classifiedAdAcceleratePackageRepository.GetAll(acceleratePackagesSpecification);
        var accelerateIds = context.Message.ModuleSubItemIds;
        
        acceleratePackages.Where(c => accelerateIds.Contains(c.ClassifiedAdAcceleratePackageId)).ForEach(f =>
        {
            f.SetPaymentId(context.Message.PaymentId);
            f.ChangeStatus(ClassifiedAdAcceleratePackageStatus.Active, nameof(ClassifiedAdPaymentCompletedConsumer));
            classifiedAdAcceleratePackageRepository.Update(f);
        });

        await bus.Publish(new ClassifiedAdEsSeedEvent(context.Message.ModuleItemId));
        await classifiedAdAcceleratePackageRepository.SaveAsync();
    }
}

public class ClassifiedAdPaymentCompletedConsumerDefinition : ConsumerDefinition<ClassifiedAdPaymentCompletedConsumer>
{
    public ClassifiedAdPaymentCompletedConsumerDefinition()
    {
        EndpointName = "activate_accelerates";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<ClassifiedAdPaymentCompletedConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(300)));
    }
}