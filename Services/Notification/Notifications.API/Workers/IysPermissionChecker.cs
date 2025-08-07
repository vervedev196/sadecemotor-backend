using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.CommunicationPermissions;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Messaging.JetIYS;

namespace Notifications.API.Workers;

public class IysPermissionChecker(IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = serviceScopeFactory.CreateScope();
            var communicationPermissionRepository = scope.ServiceProvider.GetRequiredService<ICommunicationPermissionRepository>();
            var iysService = scope.ServiceProvider.GetRequiredService<IJetIYSCommunicationPermission>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<IysPermissionChecker>>();
            
            logger.LogInformation("Starting IYSPermissionChecker");

            var waitingPermissions = communicationPermissionRepository.GetAll(new GetCommunicationPermissionSpecification()).ToList();
            var sentConsent = 0;
            var checkedConsent = 0;
            if (waitingPermissions.Count > 0)
            {
                foreach (var permission in waitingPermissions.Where(w=>w.IsSent == false))
                {
                    //send email consent
                    if (!string.IsNullOrEmpty(permission.Email))
                    {
                        var transId = await RegisterIYSEmail(iysService, permission);
                        sentConsent++;
                        if (transId != null)
                        {
                            permission.SetEmailTransaction(transId);
                        }
                    }
                    //send sms consent
                    if (!string.IsNullOrEmpty(permission.PhoneNumber))
                    {
                        var transId = await RegisterIYSMesaj(iysService, permission); 
                        sentConsent++;
                        if (transId != null)
                        {
                            permission.SetPhoneNumberTransactionId(transId);
                        }
                    }
                    
                    permission.MarkAsChecked();
                    communicationPermissionRepository.Update(permission);
                }

                await communicationPermissionRepository.SaveAsync(stoppingToken);
                
                foreach (var permission in waitingPermissions.Where(w=>w.IsSent))
                {
                    // email check
                    if (!string.IsNullOrEmpty(permission.EmailTransactionId))
                    {
                        var emailCheck = await CheckIYS(iysService, permission.EmailTransactionId);
                        checkedConsent++;
                        if (emailCheck != null)
                        {
                            permission.SetEmailConsent(emailCheck.GetValueOrDefault());
                        }
                    }
                    //sms check
                    if (!string.IsNullOrEmpty(permission.PhoneNumberTransactionId))
                    {
                        var phoneCheck = await CheckIYS(iysService, permission.PhoneNumberTransactionId);
                        checkedConsent++;
                        if (phoneCheck != null)
                        {
                            permission.SetPhoneConsent(phoneCheck.GetValueOrDefault());
                        }
                    }
                    permission.MarkAsChecked();
                    communicationPermissionRepository.Update(permission);
                }
                await communicationPermissionRepository.SaveAsync(stoppingToken);
            }
            
            logger.LogInformation("IYSPermissionChecker finished with SentConsentCount:{SentConsent} CheckedConsentCount:{CheckedConsent}",sentConsent,checkedConsent);

            await Task.Delay(TimeSpan.FromHours(12), stoppingToken);
        }
    }


    private async Task<string?> RegisterIYSEmail(IJetIYSCommunicationPermission iysService, CommunicationPermission permission)
    {
        try
        {

            var iysResult = await iysService.Register(new ConsentsRequest
            {
                Status = permission.EmailConsented.GetValueOrDefault(false) ? ConsentStatusTypes.ONAY : ConsentStatusTypes.RET,
                Recipient = permission.Email,
                ConsentDate = permission.CreatedUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                RecipientType = permission.AccountType == AccountType.Personal ? ConsentRecipientTypes.BIREYSEL : ConsentRecipientTypes.TACIR,
                Source = ConsentSourceTypes.HS_WEB,
                ReferenceId = permission.SourceId.ToString(),
                Type = ConsentChannelType.EPOSTA
            });
            return iysResult?.TransactionId;
        }
        catch (Exception e)
        {
            return null;
        }
    }

    private async Task<string?> RegisterIYSMesaj(IJetIYSCommunicationPermission iysService, CommunicationPermission permission)
    {
        try
        {
            var iysResult = await iysService.Register(new ConsentsRequest
            {
                Status = permission.PhoneNumberConsented.GetValueOrDefault(false) ? ConsentStatusTypes.ONAY : ConsentStatusTypes.RET,
                Recipient = permission.PhoneNumber,
                ConsentDate = permission.CreatedUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                RecipientType = permission.AccountType == AccountType.Personal ? ConsentRecipientTypes.BIREYSEL : ConsentRecipientTypes.TACIR,
                Source = ConsentSourceTypes.HS_WEB,
                ReferenceId = permission.SourceId.ToString(),
                Type = ConsentChannelType.MESAJ
            });
            return iysResult?.TransactionId;

        }
        catch (Exception e)
        {
            return null;
        }
        
    }

    private async Task<bool?> CheckIYS(IJetIYSCommunicationPermission iysService, string transactionId)
    {
        try
        {
            var report = await iysService.GetReport(transactionId);

            var summary = report?.Result.FirstOrDefault();
            if (summary == null)
            {
                return null;
            }

            return summary.Status == "success";
        }
        catch (Exception e)
        {
            return null;
        }
        
    }
}