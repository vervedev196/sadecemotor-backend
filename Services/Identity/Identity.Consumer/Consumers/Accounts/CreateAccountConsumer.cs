using Identity.Consumer.Exceptions;
using Identity.Data.ElasticSearch.Entities;
using Identity.Data.ElasticSearch.Interfaces;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using MassTransit;
using SadeceMotor.Shared.Contracts.Identity.Accounts;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Services;

namespace Identity.Consumer.Consumers.Accounts;

public class CreateAccountConsumer(IAccountRepository accountRepository, IElasticAccountRepository elasticAccountRepository) : IConsumer<AccountCreatedEvent>
{
    public async Task Consume(ConsumeContext<AccountCreatedEvent> context)
    {
        var getAccountByIdSpecification = new GetAccountByIdSpecification(context.Message.AccountId, "AccountPackages", "AccountPackages.Package", "BusinessAccount");
        var account = accountRepository.Get(getAccountByIdSpecification);
        if (account == null)
        {
            throw new DatabaseException($"AccountId: {context.Message.AccountId} not found");
        }

        List<AccountPackage> accountPackages = [];
        if (account.AccountPackages != null)
        {
            accountPackages = account.AccountPackages.Select(package => new AccountPackage()
                {
                    AccountId = package.AccountId,
                    PackageName = package.Package.Name,
                    PackageId = package.PackageId,
                    Id = package.AccountPackageId,
                    Status = (ElasticAccountPackageStatusType)package.Status,
                    PackageType = (ElasticAccountPackageType)package.Package.PackageType
                })
                .ToList();
        }

        var accelaratePackages = await GetAccountAccelaratePackages(context.Message.AccountId);

        var data = new Account
        {
            Id = context.Message.AccountId,
            FirstName = account.FirstName,
            LastName = account.LastName,
            CreatedUtc = account.CreatedUtc,
            Email = account.Email,
            UserName = account.UserName,
            Phone = account.PhoneNumber,
            ProfileImageUrl = account.ProfileImageUrl,
            EmailConfirmed = account.EmailConfirmed,
            PhoneNumberConfirmed = account.PhoneNumberConfirmed,
            Gender = (ElasticGenderType)account.Gender,
            AccountPackages = accountPackages,
            AccountType = (ElasticAccountType)account.AccountType,
            BirthDate = account.BirthDate,
            AcceleratePackages = accelaratePackages,
            Status = account.AccountType == AccountType.Personal ? 
                (account.IsActivated == true ? ElasticAccountStatusType.Active : ElasticAccountStatusType.Draft) :
                (ElasticAccountStatusType)account.BusinessAccount.Status
        };

        elasticAccountRepository.Create(data);
    }

    private async Task<List<AccountClassifiedAdAcceleratePackage>> GetAccountAccelaratePackages(Guid accountId)
    {
        var acceleratePackagesByAccountIdResponse = await ClassifiedAdGrpcClient.GetAcceleratePackagesByAccountId(accountId);

        if (acceleratePackagesByAccountIdResponse == null)
            return [];

        return acceleratePackagesByAccountIdResponse.AcceleratedPackages.Select(accelerateByAccount => new AccountClassifiedAdAcceleratePackage
        {
            Id = Guid.Parse(accelerateByAccount.Id),
            AcceleratePackageId = Guid.Parse(accelerateByAccount.AcceleratePackageId),
            ClassifiedAdId = Guid.Parse(accelerateByAccount.ClassifiedAdId),
            AcceleratePackageName = accelerateByAccount.AcceleratePackageName,
            AcceleratePackagePeriod = accelerateByAccount.AcceleratePackagePeriod,
            EndDate = accelerateByAccount.AcceleratePackegeEndTime.ToDateTime(),
            AcceleratePlace = (ElasticAcceleratePlace)accelerateByAccount.AcceleratePlace,
            Status = (ElasticAcceleratePackageStatus)accelerateByAccount.Status
        }).ToList();
    }
}

public class CreateAccountConsumerDefinition : ConsumerDefinition<CreateAccountConsumer>
{
    public CreateAccountConsumerDefinition()
    {
        EndpointName = "create_account";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<CreateAccountConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000));
    }
}