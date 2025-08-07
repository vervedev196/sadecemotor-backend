using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Discovers.GetAll;

public class GetAllDiscoversRequest : IRequest<Response<GetAllDiscoversResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    public DateTime? FromPostDate { get; set; }
    public DateTime? FromListingDate { get; set; }
    public DiscoverableType DiscoverableType { get; set; }
}


public enum DiscoverableType
{
    All,
    Social,
    Listing,
    Liked
}