using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.ContentPages.Get;

public class GetContentPageRequest(Guid contentPageId) : IRequest<Response<GetContentPageResponse>>
{
    [JsonIgnore] public Guid ContentPageId { get; set; } = contentPageId;
}