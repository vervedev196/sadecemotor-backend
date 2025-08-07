using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Albums.Update;

public class UpdateAlbumRequest : IRequest
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid AlbumId { get; set; }
    [JsonIgnore] public string? ModifiedBy { get; set; }
    public string? Name { get; set; }
    public string? Brand { get; set; }
    public List<string>? Images { get; set; }
}