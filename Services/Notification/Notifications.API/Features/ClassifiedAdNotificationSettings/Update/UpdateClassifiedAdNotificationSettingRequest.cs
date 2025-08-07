using InfluxDB.Client.Core.Exceptions;
using MediatR;
using Newtonsoft.Json;

namespace Notifications.API.Features.ClassifiedAdNotificationSettings.Update;

public class UpdateClassifiedAdNotificationSettingRequest : IRequest
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid ClassifiedAdId { get; set; }
    public bool EmailNotification { get; set; }
    public bool PushNotification { get; set; }
    public bool HasPriceLimit { get; set; }
    public decimal? PriceLimit { get; set; }
    public bool IsEnabled { get; set; }
}