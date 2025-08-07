using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Create;

public class CreateFavoriteClassifiedAdListRequest : IRequest<Response<CreateFavoriteClassifiedAdListResponse>>
{
    public string Name { get; set; }
    public bool SmsNotification { get; set; }
    public bool EmailNotification { get; set; }
    [JsonIgnore] public string CreatedBy { get; set; }
    internal Guid AccountId { get; set; }
}