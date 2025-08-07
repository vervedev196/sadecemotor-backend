using Identity.Consumer.Exceptions;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.AccountPackages;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace Identity.Consumer.Consumers.AccountPackages;

public class QuotaDecreaseConsumer(
    IAccountPackageRepository accountPackageRepository,
    IAccountPackageFeatureUsageRepository accountPackageFeatureUsageRepository) : IConsumer<ClassifiedAdApprovedEvent>
{
    public async Task Consume(ConsumeContext<ClassifiedAdApprovedEvent> context)
    {
        var accountPackageSpecification =
            new GetAccountPackageByAccountIdSpecification(context.Message.AccountId, "AccountPackageFeatures");
        var accountPackages = accountPackageRepository.GetAll(accountPackageSpecification).Where(w => w.EndDate >= DateTime.UtcNow && w.Status == AccountPackageStatus.Active).ToList();
        if (accountPackages == null || accountPackages.Count == 0)
        {
            throw new DatabaseException($"AccountPackages For accountId: {context.Message.AccountId} not found");
        }

        var activeAccountPackages =
            accountPackages.OrderBy(o => o.EndDate).FirstOrDefault();

        if (activeAccountPackages == null)
        {
            throw new DatabaseException($"Active AccountPackages For accountId: {context.Message.AccountId} not found");
        }

        if (!context.Message.AccelerateKeys.Contains(AcceleratePlace.ExtraClassifiedAdQuota.ToString()))
        {
            var accelerateFeature = activeAccountPackages.AccountPackageFeatures.FirstOrDefault(w =>
                w.PackageFeatureType == PackageFeatureType.ClassifiedAdQuota);

            if (accelerateFeature is { PackageFeatureTypeQuota: > 0 })
            {
                var usage = new AccountPackageFeatureUsage(accelerateFeature.AccountPackageFeatureId, 1);
                accountPackageFeatureUsageRepository.Add(usage);
            }
        }

        if (context.Message.AccelerateKeys.Count == 0)
        {
            await accountPackageFeatureUsageRepository.SaveAsync();
            return;
        }

        foreach (var key in context.Message.AccelerateKeys)
        {
            var accelerateFeature = activeAccountPackages.AccountPackageFeatures.FirstOrDefault(w =>
                w.PackageFeatureType == PackageFeatureType.ClassifiedAdAcceleratorQuota &&
                w.PackageFeatureTypeKey == key);
            if (accelerateFeature is not { PackageFeatureTypeQuota: > 0 }) continue;

            var usage = new AccountPackageFeatureUsage(accelerateFeature.AccountPackageFeatureId, 1);
            accountPackageFeatureUsageRepository.Add(usage);
        }
        await accountPackageFeatureUsageRepository.SaveAsync();
    }
}

public class QuotaDecreaseConsumerDefinition : ConsumerDefinition<QuotaDecreaseConsumer>
{
    public QuotaDecreaseConsumerDefinition()
    {
        EndpointName = "account_packages_quota_decrease";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<QuotaDecreaseConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000));
    }
}