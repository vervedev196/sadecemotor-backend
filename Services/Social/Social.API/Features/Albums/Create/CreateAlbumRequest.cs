using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Albums.Create;

public class CreateAlbumRequest : IRequest<Response<CreateAlbumResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public string? CreatedBy { get; set; }
    public string? Name { get; set; }
    public string? Brand { get; set; }
    public List<string>? Images { get; set; }
}