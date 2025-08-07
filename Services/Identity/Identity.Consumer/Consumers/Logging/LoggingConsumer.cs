using Identity.Data.ElasticSearch.Entities;
using Identity.Data.ElasticSearch.Interfaces;
using MassTransit;
using Microsoft.Extensions.Logging;
using SadeceMotor.Shared.Contracts.Logging;

namespace Identity.Consumer.Consumers.Logging;

public class LoggingConsumer(ILogger<LoggingConsumer> logger, IElasticAccountActionLogRepository elasticAccountActionLogRepository)
    : IConsumer<LogMessageEvent>
{
    public Task Consume(ConsumeContext<LogMessageEvent> context)
    {
        logger.Log(LogLevel.Information, "Log consumer logged request Id: {@Id}", context.Message.RequestId);
        elasticAccountActionLogRepository.Create(new AccountActionLog()
        {
            Id = context.Message.RequestId,
            ConnectionId = context.Message.ConnectionId,
            RequestUrl = context.Message.RequestUrl,
            RequestBody = context.Message.RequestBody,
            RequestMethod = context.Message.RequestMethod,
            QueryParams = context.Message.QueryParams,
            ClientIp = context.Message.ClientIp,
            RequestTime = context.Message.RequestTime,
            ResponseStatus = context.Message.ResponseStatus,
            UserAgent = context.Message.UserAgent,
            AccountId = context.Message.AccountId,
            IsAuthenticated = context.Message.IsAuthenticated,
            ResponseBody = context.Message.ResponseBody,
            ResponseTime = context.Message.ResponseTime
        });
        
        return Task.CompletedTask;
    }
    
}
public class LoggingConsumerDefinition : ConsumerDefinition<LoggingConsumer>
{
    public LoggingConsumerDefinition()
    {
        EndpointName = "user_action_logging";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<LoggingConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 2000, 4000, 10000));
    }
}