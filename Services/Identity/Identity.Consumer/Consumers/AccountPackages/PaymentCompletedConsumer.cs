using Identity.Data.Relational.Enums;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Repositories;
using Identity.Data.Relational.Specifications.AccountPackages;
using MassTransit;
using SadeceMotor.Shared.Contracts.Payment;

namespace Identity.Consumer.Consumers.AccountPackages;

public class PaymentCompletedConsumer(IAccountPackageRepository accountPackageRepository) : IConsumer<AccountPackagePaymentCompleted>
{
    public async Task Consume(ConsumeContext<AccountPackagePaymentCompleted> context)
    {
        var accountPackageSpecification = new GetAccountPackageByIdSpecification(context.Message.AccountPackageId);
        var accountPackage = accountPackageRepository.Get(accountPackageSpecification);

        if (accountPackage == null)
        {
            throw new Exception("Account package not found");
        }

        accountPackage.SetStatus(AccountPackageStatus.Active);
        accountPackage.SetPayment(context.Message.PaymentId);

        var accountPackagesSpecification = new GetAccountPackageByAccountIdSpecification(accountPackage.AccountId);
        var accountPackages = accountPackageRepository.GetAll(accountPackagesSpecification);
        var oldAccountPackages = accountPackages
            .Where(w =>
                w.AccountPackageId != accountPackage.AccountPackageId &&
                w.EndDate > DateTime.UtcNow &&
                w.Status == AccountPackageStatus.Active);
        var date = oldAccountPackages.Max(w => w.EndDate);

        DateTime endDate;
        if (date != null)
        {
            endDate = accountPackage.PackagePeriod == PackagePeriod.Monthly
                ? date.Value.AddMonths(1)
                : date.Value.AddYears(1);
        }
        else
        {
            endDate = accountPackage.PackagePeriod == PackagePeriod.Monthly
                ? DateTime.UtcNow.AddMonths(1)
                : DateTime.UtcNow.AddYears(1);
        }

        accountPackage.SetDates(date ?? DateTime.UtcNow, endDate);
        accountPackageRepository.Update(accountPackage);
        await accountPackageRepository.SaveAsync();
    }
}

public class PaymentCompletedConsumerDefinition : ConsumerDefinition<PaymentCompletedConsumer>
{
    public PaymentCompletedConsumerDefinition()
    {
        EndpointName = "account_package_payment_completed";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<PaymentCompletedConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000));
    }
}