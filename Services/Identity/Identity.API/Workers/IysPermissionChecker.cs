using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.AccountCommunicationPermissions;
using SadeceMotor.Shared.Messaging.JetIYS;

namespace Identity.API.Workers;

public class IysPermissionChecker(IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = serviceScopeFactory.CreateScope();
            var accountCommunicationPermissionRepository = scope.ServiceProvider.GetRequiredService<IAccountCommunicationPermissionRepository>();
            var iysCommunicationPermission = scope.ServiceProvider.GetRequiredService<IJetIYSCommunicationPermission>();
            
            var accountPermissionsSpecification = new GetAllWaitingAccountsCommunicationPermissionSpecification();
            var accountPermissions = accountCommunicationPermissionRepository.GetAll(accountPermissionsSpecification).ToList();
            
            if (accountPermissions.Count > 0)
            {
                foreach (var accountCommunicationPermission in accountPermissions)
                {
                    var report = await iysCommunicationPermission.GetReport(accountCommunicationPermission.PhoneTransactionId, stoppingToken);
                    if (report == null)
                    {
                        continue;
                    }

                    var summary = report.Result.FirstOrDefault();
                    if (summary == null)
                    {
                        continue;
                    }

                    if (summary.Status == "success")
                    {
                        accountCommunicationPermission.MarkAsCompleted();
                    }
                    else
                    {
                        accountCommunicationPermission.MarkAsFailed();
                    }

                    accountCommunicationPermissionRepository.Update(accountCommunicationPermission);
                }

                await accountCommunicationPermissionRepository.SaveAsync(stoppingToken);
            }

            await Task.Delay(TimeSpan.FromHours(5), stoppingToken);
        }
    }
}