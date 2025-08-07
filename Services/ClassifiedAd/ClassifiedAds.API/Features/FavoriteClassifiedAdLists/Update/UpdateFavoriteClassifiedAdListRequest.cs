using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Update;

public class UpdateFavoriteClassifiedAdListRequest : IRequest
{
    public string Name { get; set; }
    public bool SmsNotification { get; set; }
    public bool EmailNotification { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
    internal Guid AccountId { get; set; }
    internal Guid ListId { get; set; }
}