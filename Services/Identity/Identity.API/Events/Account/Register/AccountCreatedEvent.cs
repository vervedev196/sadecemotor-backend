using DeviceDetectorNET;
using DeviceDetectorNET.Parser;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.ValueObjects;
using Identity.Data.Relational.Enums;
using Identity.Data.Relational.Specifications.Packages;
using MediatR;
using Microsoft.Extensions.Primitives;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Events.Account.Register;

public class AccountCreatedEvent(Guid accountId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
    public Guid AccountId { get; } = accountId;
}

public class CreateAccountDefaultPackageEventHandler(ILogger<CreateAccountDefaultPackageEventHandler> logger, IPackageRepository packageRepository, IAccountPackageRepository accountPackageRepository) : INotificationHandler<AccountCreatedEvent>
{
    public async Task Handle(AccountCreatedEvent notification, CancellationToken cancellationToken)
    {
        
        logger.LogInformation("Default package is creating for {AccountId}.", notification.AccountId);
        
        var defaultPackageSpecification = new GetPackageSpecification(PackageType.ClassifiedAdBasic, true, "PackageFeatures");
        var package = packageRepository.Get(defaultPackageSpecification);

        if (package == null)
        {
            logger.LogError("Default package not found for {AccountId}.", notification.AccountId);
            logger.LogInformation("Default package is creation failed for {AccountId}.", notification.AccountId);
        }
        else
        {
            var price = package.PackagePeriodPrices.Find(f => f.Period == PackagePeriod.Yearly);

            if (price is null)
            {
                logger.LogError("Default package price not found for {AccountId}.", notification.AccountId);
            }
            
            var accountPackage = new AccountPackage(notification.AccountId, package.PackageId, PackagePeriod.Yearly, price?.Price ?? new Money(0), nameof(AccountCreatedEvent));
            accountPackage.SetDates(DateTime.UtcNow, DateTime.UtcNow.AddYears(1));
            accountPackage.SetAsPaymentFree();
            accountPackage.SetPackageFeatures(package.PackageFeatures.Select(f => new AccountPackageFeature(f.Name, f.PackageFeatureType, f.PackageFeatureTypeKey, f.PackageFeatureTypeQuota)).ToList());
            accountPackageRepository.Add(accountPackage);
            await accountPackageRepository.SaveAsync(cancellationToken);
            logger.LogInformation("Default package is created for {AccountId}.", notification.AccountId);
        }
    }
}


public class LogRegistrationEmailEventHandler(ILogger<LogRegistrationEmailEventHandler> logger,IHttpContextAccessor httpContextAccessor, IAccountLogRepository accountLogRepository) : INotificationHandler<AccountCreatedEvent>
{
    public async Task Handle(AccountCreatedEvent @event, CancellationToken cancellationToken)
    {
        var accountLog =
            new AccountLog(@event.AccountId, "register");
        accountLog.SetTimeStamp(@event.OccurredAt);


        DeviceDetector.SetVersionTruncation(VersionTruncation.VERSION_TRUNCATION_NONE);

        var userAgent = httpContextAccessor.HttpContext?.Request.Headers.UserAgent ?? StringValues.Empty;
        var headers = httpContextAccessor.HttpContext?.Request.Headers.ToDictionary(a => a.Key, a => a.Value.ToArray().FirstOrDefault());
        var clientHints = ClientHints.Factory(headers);

        var dd = new DeviceDetector(userAgent, clientHints);
        dd.Parse();
        if (dd.IsBot())
        {
            // handle bots,spiders,crawlers,...
            var botInfo = dd.GetBot();
            accountLog.SetUserAgent(userAgent.ToString(), "bot","bot","bot",botInfo.Match.Name,botInfo.Match.Name);
        }
        else
        {
            accountLog.SetUserAgent(userAgent.ToString(), dd.GetBrowserClient().Match?.Name ?? string.Empty,
                dd.GetDeviceName() ?? string.Empty, dd.GetOs().Match?.Name ?? string.Empty, dd.GetBrandName(), dd.GetModel());
        }
        accountLogRepository.Add(accountLog);

        await accountLogRepository.SaveAsync(cancellationToken);
    }
}