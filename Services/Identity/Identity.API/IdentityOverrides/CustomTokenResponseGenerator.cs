using DeviceDetectorNET;
using DeviceDetectorNET.Parser;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using IdentityServer4.Validation;
using Microsoft.Extensions.Primitives;

namespace Identity.API.IdentityOverrides;
public class CustomTokenResponseGenerator(
    IHttpContextAccessor httpContextAccessor,
    IAccountLogRepository accountLogRepository) : ICustomTokenRequestValidator
{
    public async Task ValidateAsync(CustomTokenRequestValidationContext context)
    {
        var accountLog =
            new AccountLog(Guid.Parse(context.Result.ValidatedRequest.Subject.FindFirst("sub")?.Value ?? string.Empty),
                "login");

        DeviceDetector.SetVersionTruncation(VersionTruncation.VERSION_TRUNCATION_NONE);

        var userAgent = httpContextAccessor.HttpContext?.Request.Headers.UserAgent ?? StringValues.Empty;
        var headers = httpContextAccessor.HttpContext?.Request.Headers.ToDictionary(a => a.Key, a => a.Value.ToArray().FirstOrDefault());
        var clientHints = ClientHints.Factory(headers); // client hints are optional

        var dd = new DeviceDetector(userAgent, clientHints);
        // Bots can be skipped for performance increase
        //dd.DiscardBotInformation();
        //dd.SkipBotDetection();
        dd.Parse();
        if (dd.IsBot())
        {
            // handle bots,spiders,crawlers,...
            var botInfo = dd.GetBot();
            accountLog.SetUserAgent(userAgent.ToString(), botInfo.Match.Producer.Name ?? string.Empty,"bot","bot",botInfo.Match.Name,botInfo.Match.Name);
        }
        else
        {
            accountLog.SetUserAgent(userAgent.ToString(), dd.GetBrowserClient().Match?.Name ?? string.Empty,
                dd.GetDeviceName() ?? string.Empty, dd.GetOs().Match?.Name ?? string.Empty, dd.GetBrandName() ?? string.Empty, dd.GetModel() ?? string.Empty);
        }
       
        accountLogRepository.Add(accountLog);

        await accountLogRepository.SaveAsync();
    }
}