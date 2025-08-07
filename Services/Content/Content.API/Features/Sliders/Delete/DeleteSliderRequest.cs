using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.Sliders.Delete;

public class DeleteSliderRequest(Guid sliderId, string deletedBy) : IRequest
{
    public Guid Id { get; } = sliderId;
    [JsonIgnore] public string DeletedBy { get; } = deletedBy;
}