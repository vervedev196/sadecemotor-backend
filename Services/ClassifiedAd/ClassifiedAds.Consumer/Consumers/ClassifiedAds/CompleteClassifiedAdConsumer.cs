using System.Text;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using Microsoft.Extensions.Logging;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Contracts.Emails;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class CompleteClassifiedAdConsumer(IClassifiedAdRepository classifiedAdRepository, IBus bus, ILogger<CompleteClassifiedAdConsumer> logger) : IConsumer<ClassifiedAdCompletedEvent>
{
    public async Task Consume(ConsumeContext<ClassifiedAdCompletedEvent> context)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(context.Message.ClassifiedAdId);
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);
        if (classifiedAd == null)
        {
            return;
        }
        if (Environment.GetEnvironmentVariable("RELEASE_TYPE") == "Production" && context.Message.NotificationType == NotificationType.ClassifiedAdCompleted)
        {
            // mail gönderimi 31.12.2024'te Murat Bey in isteği ile kapatıldı.
            //await NotifyBackoffice(classifiedAd);
            await SendSlackNotificationProd(classifiedAd);
        }
        
        if (Environment.GetEnvironmentVariable("RELEASE_TYPE") == "PreProduction" && context.Message.NotificationType == NotificationType.ClassifiedAdCompleted)
        {
            await SendSlackNotificationTest(classifiedAd);
        }
    }
   
    private async Task NotifyBackoffice(Data.Relational.Entities.ClassifiedAd classifiedAd)
    {
        await bus.Publish(new EmailSendEvent("salkim@sadecemotor.com", "İlan Güncellemesi", $"{classifiedAd?.CreatedUtc} Tarihinde oluşturulan [{classifiedAd?.Slug}-{classifiedAd?.ClassifiedAdNumber}] ilan güncellendi."));
    }
    
    /// <summary>
    /// Slack'e dinamik ilan no ve tarih bilgisi ile POST isteği gönderen metod.
    /// </summary>
    private async Task SendSlackNotificationProd(Data.Relational.Entities.ClassifiedAd classifiedAd)
    {
        // Slack webhook URL
        var url = "https://hooks.slack.com/services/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";

        // Gönderilecek veriyi modelleyen anonim nesne (Slack 'blocks' yapısı)
        var payload = new
        {
            blocks = new object[]
            {
                new
                {
                    type = "header",
                    text = new
                    {
                        type = "plain_text",
                        text = "Sadece Motor - Bildirim",
                        emoji = true
                    }
                },
                new
                {
                    type = "section",
                    fields = new object[]
                    {
                        new { type = "mrkdwn", text = "*Type:*\nOnay Bekliyor" },
                        new { type = "mrkdwn", text = $"*İlan No by:*\n<{classifiedAd.ClassifiedAdNumber}>" }
                    }
                },
                new
                {
                    type = "section",
                    fields = new object[]
                    {
                        new { type = "mrkdwn", text = $"*When:*\n {classifiedAd.CreatedUtc:dd.MM.yyyy HH:mm}" }
                    }
                }
            }
        };

        var jsonPayload = System.Text.Json.JsonSerializer.Serialize(payload);

        using var httpClient = new HttpClient();
        using var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        try
        {
            var response = await httpClient.PostAsync(url, content);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Slack mesajı gönderilemedi. Status Code: {ResponseStatusCode}", response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Slack webhook gönderim hatası: {ex.Message}");
        }
    }
    
    /// <summary>
    /// Preprod ortamda aktif ilan webhooku
    /// </summary>
    /// <param name="classifiedAd">İlan verisi</param>
    /// <exception cref="Exception"></exception>
    private async Task SendSlackNotificationTest(Data.Relational.Entities.ClassifiedAd classifiedAd)
    {
        // Slack webhook URL
        var url = "https://hooks.slack.com/services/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";

        // Gönderilecek veriyi modelleyen anonim nesne (Slack 'blocks' yapısı)
        var payload = new
        {
            blocks = new object[]
            {
                new
                {
                    type = "header",
                    text = new
                    {
                        type = "plain_text",
                        text = "Sadece Motor - Bildirim",
                        emoji = true
                    }
                },
                new
                {
                    type = "section",
                    fields = new object[]
                    {
                        new { type = "mrkdwn", text = "*Type:*\nOnay Bekliyor" },
                        new { type = "mrkdwn", text = $"*İlan No by:*\n<{classifiedAd.ClassifiedAdNumber}>" }
                    }
                },
                new
                {
                    type = "section",
                    fields = new object[]
                    {
                        new { type = "mrkdwn", text = $"*When:*\n {classifiedAd.CreatedUtc:dd.MM.yyyy HH:mm}" }
                    }
                }
            }
        };

        var jsonPayload = System.Text.Json.JsonSerializer.Serialize(payload);

        using var httpClient = new HttpClient();
        using var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        try
        {
            var response = await httpClient.PostAsync(url, content);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Slack mesajı gönderilemedi. Status Code: {ResponseStatusCode}", response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Slack webhook gönderim hatası: {ex.Message}");
        }
    }
}

public class CompleteClassifiedAdConsumerDefinition : ConsumerDefinition<CompleteClassifiedAdConsumer>
{
    public CompleteClassifiedAdConsumerDefinition()
    {
        EndpointName = "complete_classified_ad";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<CompleteClassifiedAdConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}