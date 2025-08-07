using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SadeceMotor.Shared.Contracts.LoginCodes;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Identity.Consumer.Consumers.RequestLoginCodes;

public class LoginCodeRequestedConsumer(ILogger<LoginCodeRequestedConsumer> logger,
    IConfiguration configuration,
    ISmsService smsService)
    : IConsumer<LoginCodeRequested>
{
    public async Task Consume(ConsumeContext<LoginCodeRequested> context)
    {
        try
        {
            var notification = context.Message;
            
            logger.LogInformation("Login verification sending to {PhoneNumber} with Validation Code {ValidationCode}", notification.PhoneNumber, notification.Code);
            
            await smsService.SendAsync(notification.PhoneNumber, $"Merhaba {notification.FirstName}. Giriş için doğrulama kodunuz: {notification.Code}");
            
            logger.LogInformation("Login verification sent to {PhoneNumber}", notification.PhoneNumber);
        }
        catch (Exception e)
        {
            logger.LogError("{@Exception}", e);
        }
    }
    private string GetPathByEnvironment()
    {
        var environment = configuration["RELEASE_TYPE"];
        return environment switch
        {
            "Production" => "Assets/EmailTemplates/Login/LoginVerificationProduction.html",
            "PreProduction" => "Assets/EmailTemplates/Login/LoginVerificationPreProduction.html",
            _ => "Assets/EmailTemplates/Login/LoginVerification.html"
        };
    }
}
public class LoginCodeRequestedConsumerDefinition : ConsumerDefinition<LoginCodeRequestedConsumer>
{
    public LoginCodeRequestedConsumerDefinition()
    {
        EndpointName = "request_login_code";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<LoginCodeRequestedConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}