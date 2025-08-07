using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAds.Create;

public class CreateFavoriteClassifiedAdRequest : IRequest<Response<CreateFavoriteClassifiedAdResponse>>
{
    [JsonIgnore] public Guid FavoriteClassifiedAdListId { get; set; }
    public Guid ClassifiedAdId { get; set; }
    [JsonIgnore] public string CreatedBy { get; set; } 
    [JsonIgnore] public Guid AccountId { get; set; } 
}