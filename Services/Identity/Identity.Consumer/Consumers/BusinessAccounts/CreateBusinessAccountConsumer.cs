using Identity.Consumer.Exceptions;
using Identity.Data.ElasticSearch.Entities;
using Identity.Data.ElasticSearch.Interfaces;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MassTransit;
using SadeceMotor.Shared.Contracts.Identity.BusinessAccounts;
using SadeceMotor.Shared.Services;

namespace Identity.Consumer.Consumers.BusinessAccounts;

public class CreateBusinessAccountConsumer(IBusinessAccountRepository businessAccountRepository, IElasticBusinessAccountRepository elasticBusinessAccountRepository) : IConsumer<BusinessAccountCreatedEvent>
{
    public async Task Consume(ConsumeContext<BusinessAccountCreatedEvent> context)
    {//TODO:paket eklensin buraya
        var getBusinessAccountByAccountIdSpecification = new GetBusinessAccountByAccountIdSpecification(context.Message.AccountId, "Account.AccountPackages.Package");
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
        
        var activeClassifiedAdCountResponse = await ClassifiedAdGrpcClient.GetActiveClassifiedAdCount([context.Message.AccountId]);
        var anyComplaintByCustomerResponse = await ClassifiedAdGrpcClient.AnyComplaintByCustomers([context.Message.AccountId]);

        data.ActiveAdCount = activeClassifiedAdCountResponse.CustomerClassifiedAd.FirstOrDefault()?.ClassifiedAdCount;
        data.AnyComplaint = anyComplaintByCustomerResponse.AnyComplaintByCustomer.FirstOrDefault()?.HasComplaint;

        elasticBusinessAccountRepository.Create(data);
    }
}

public class CreateBusinessAccountConsumerDefinition : ConsumerDefinition<CreateBusinessAccountConsumer>
{
    public CreateBusinessAccountConsumerDefinition()
    {
        EndpointName = "create_business_account";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<CreateBusinessAccountConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000));
    }
}