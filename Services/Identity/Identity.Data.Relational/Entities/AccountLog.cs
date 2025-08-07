using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Entities;

public class AccountLog : IEntity
{
    public Guid AccountLogId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public string ActionType { get; protected set; }
    public string? Platform { get; protected set; }
    public string? DeviceType { get; protected set; }
    public string? OS { get; protected set; }
    public string? Brand { get; protected set; }
    public string? Model { get; protected set; }
    public string? UserAgent { get; protected set; }
    public DateTime TimeStamp { get; private set; }
    

    public AccountLog(Guid accountId, string actionType)
    {
        AccountLogId = Guid.NewGuid();
        TimeStamp = DateTime.UtcNow;
        AccountId = accountId;
        ActionType = actionType;
    }

    public void SetUserAgent(string? userAgent, string? platform, string? deviceType, string? os, string? brand, string? model)
    {
        UserAgent = userAgent;
        DeviceType = deviceType;
        Platform = platform;
        OS = os;
        Brand = brand;
        Model = model;
    }

    public void SetTimeStamp(DateTime timeStamp)
    {
        TimeStamp = timeStamp;
    }
}