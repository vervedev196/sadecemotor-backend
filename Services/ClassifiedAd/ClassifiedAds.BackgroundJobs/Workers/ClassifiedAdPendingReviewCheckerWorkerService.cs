using System.Text;
using ClassifiedAds.BackgroundJobs.Interfaces;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.BackgroundJobs.Workers;

public class ClassifiedAdPendingReviewCheckerWorkerService(
    IElasticClassifiedAdRepository elasticClassifiedAdRepository,
    IEmailService emailService,
    IConfiguration configuration,
    ILogger<ClassifiedAdPendingReviewCheckerWorkerService> logger) : IWorkerService
{
    public async Task Execute()
    {
        var activeWaitingReviewAds = elasticClassifiedAdRepository
            .GetByStatus(ElasticClassifiedAdStatusType.PendingReview, 0, 20).Result;

        if (activeWaitingReviewAds.Documents.Count == 0) return;

        StringBuilder sb = new StringBuilder();
        var templatePath = "Assets/EmailTemplates/Listings/ListingsWaitingApproval.html";
        var listDividerPath = "Assets/EmailTemplates/Listings/ListingsWaitingApprovalListDivider.html";
        var listItemPath = "Assets/EmailTemplates/Listings/ListingsWaitingApprovalListItem.html";
        var templateBody = await File.ReadAllTextAsync(templatePath);
        var listDivider = await File.ReadAllTextAsync(listDividerPath);
        var listItem = await File.ReadAllTextAsync(listItemPath);

        foreach (var ad in activeWaitingReviewAds.Documents)
        {
            sb.Append(listItem.Replace("{listing_image_url}",
                    ad.Media?.FirstOrDefault(f => f.IsCover)?.Url.ToAbsoluteUrl() ?? string.Empty)
                .Replace("{listing_title}", ad.Title)
                .Replace("{listing_number}", ad.ClassifiedAdNumber.ToString())
                .Replace("{listing_created_at}",
                    ad.CreatedUtc?.AddHours(3).ToString("dd.MM.yyyy HH:mm") ?? string.Empty));
            if (ad != activeWaitingReviewAds.Documents.Last())
            {
                sb.Append(listDivider);
            }
        }


        //logger.LogInformation("Login verification sending to {EmailAddress} with Validation Code {ValidationCode}",
        //    notification.Email, notification.Code);


        templateBody = templateBody.Replace("{listings}", sb.ToString());

        var emailConfigs = configuration.GetValue<string>("Workers:ClassifiedAd:PendingReviewChecker:Emails")
            .Split(",");

        foreach (var emailConfig in emailConfigs)
        {
            string firstName, email = string.Empty;

            if (emailConfig.Contains(":"))
            {
                var splitResult = emailConfig.Split(":");
                firstName = splitResult[0];
                email = splitResult[1];
            }
            else
            {
                firstName = emailConfig;
                email = emailConfig;
            }

            await emailService.SendAsync(new EmailData
            {
                Subject = $"{DateTime.UtcNow.AddHours(3).ToString("MMM-dd HH:mm")} Sadece Motor - Onay Bekleyen İlanlar",
                ToEmail = email,
                HtmlBody = templateBody.Replace("{first_name}", firstName).Replace("{description}", "Onay Bekleyen Yeni İlanlarınız Var"),
                ToFullName = email,
                DynamicFields = new Dictionary<string, string>()
            });
        }

        //logger.LogInformation("Login verification sent to {EmailAddress}", notification.Email);
    }
}