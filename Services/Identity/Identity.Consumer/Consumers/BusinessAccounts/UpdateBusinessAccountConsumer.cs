using Identity.Consumer.Exceptions;
using Identity.Data.ElasticSearch.Entities;
using Identity.Data.ElasticSearch.Interfaces;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MassTransit;
using SadeceMotor.Shared.Contracts.Identity.BusinessAccounts;
using SadeceMotor.Shared.Services;

namespace Identity.Consumer.Consumers.BusinessAccounts;

public class UpdateBusinessAccountConsumer(IBusinessAccountRepository businessAccountRepository, IElasticBusinessAccountRepository elasticBusinessAccountRepository)
    : IConsumer<BusinessAccountUpdatedEvent>
{
    public async Task Consume(ConsumeContext<BusinessAccountUpdatedEvent> context)
    {
        var getBusinessAccountByAccountIdSpecification = new GetBusinessAccountByAccountIdSpecification(context.Message.AccountId, "Account");
        var businessAccount = businessAccountRepository.Get(getBusinessAccountByAccountIdSpecification);
        if (businessAccount == null)
        {
            throw new DatabaseException($"AccountId: {context.Message.AccountId} not found");
        }

        List<AccountPackage> accountPackages = [];
        if (businessAccount.Account.AccountPackages != null)
        {
            accountPackages = businessAccount.Account.AccountPackages.Select(package => new AccountPackage()
                {
                    AccountId = package.AccountId,
                    PackageName = package.Package.Name,
                    PackageId = package.PackageId,
                    Id = package.AccountPackageId,
                    Status = (ElasticAccountPackageStatusType)package.Status
                })
                .ToList();
        }

        var data = new BusinessAccount()
        {
            Id = businessAccount.BusinessAccountId,
            AccountId = businessAccount.AccountId,
            FirstName = businessAccount.Account.FirstName,
            LastName = businessAccount.Account.LastName,
            Email = businessAccount.Email,
            PhoneNumber = businessAccount.Phone,
            ProfileImageUrl = businessAccount.Account.ProfileCoverImageUrl != null ? businessAccount.Account.ProfileCoverImageUrl : businessAccount.Account.ProfileImageUrl,
            Name = businessAccount.Name,
            CommercialTitle = businessAccount.CommercialTitle,
            TaxNumber = businessAccount.TaxNumber,
            AgreementVersion = businessAccount.AgreementVersion,
            Address = businessAccount.Address,
            IdentityNumber = businessAccount.IdentityNumber,
            AccountType = (ElasticAccountType)businessAccount.Account.AccountType,
            Gender = (ElasticGenderType)businessAccount.Account.Gender,
            AccountPackages = accountPackages
        };

        var activeClassifiedAdCountResponse = await ClassifiedAdGrpcClient.GetActiveClassifiedAdCount([context.Message.AccountId], cancellationToken: context.CancellationToken);
        var anyComplaintByCustomerResponse = await ClassifiedAdGrpcClient.AnyComplaintByCustomers([context.Message.AccountId], cancellationToken: context.CancellationToken);

        data.ActiveAdCount = activeClassifiedAdCountResponse.CustomerClassifiedAd.FirstOrDefault()?.ClassifiedAdCount;
        data.AnyComplaint = anyComplaintByCustomerResponse.AnyComplaintByCustomer.FirstOrDefault()?.HasComplaint;

        elasticBusinessAccountRepository.Update(data);
    }
}

public class UpdateBusinessAccountConsumerDefinition : ConsumerDefinition<UpdateBusinessAccountConsumer>
{
    public UpdateBusinessAccountConsumerDefinition()
    {
        EndpointName = "update_business_account";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<UpdateBusinessAccountConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000));
    }
}