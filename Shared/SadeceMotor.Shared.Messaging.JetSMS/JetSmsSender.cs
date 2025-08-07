using Microsoft.Extensions.Configuration;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Messaging.JetSMS.SMSService;

namespace SadeceMotor.Shared.Messaging.JetSMS;

public class JetSmsSender(IConfiguration configuration) : ISmsService
{
    private readonly string _username = configuration["JetSms:username"];
    private readonly string _password = configuration["JetSms:password"];
    private readonly string _originator = configuration["JetSms:originator"];
    private readonly string _channel = configuration["JetSms:channel"];
    private readonly SMSServiceSoapClient _client = new(SMSServiceSoapClient.EndpointConfiguration.SMSServiceSoap);

    public async Task SendAsync(string to, string body, CancellationToken cancellationToken = default)
    {
        var response = await _client.SendSMS_V2Async(
            _username, 
            _password, 
            _originator, 
            null, 
            null, 
            null,
            [body],
            [to],
            null, 
            null, 
            null, 
            _channel, 
            null, 
            null,
            null,
            enmOnLengthProblem.SendAllPackage, 
            null, 
            null,
            null, 
            null, 
            null, 
            null, 
            null, 
            null, 
            null, 
            null, 
            null,
            null,
            null, 
            null, 
            null, 
            null);

        if (response.Body.SendSMS_V2Result.ResponseCode != "00")
        {
            throw new Exception("SMS gönderimi başarısız");
        }
    }
}