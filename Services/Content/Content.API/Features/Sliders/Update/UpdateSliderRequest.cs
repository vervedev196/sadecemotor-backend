using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.Sliders.Update;

public class UpdateSliderRequest : IRequest
{
    [JsonIgnore] internal Guid SliderId { get; set; }
    public SliderPosition SliderPosition { get; set; }
    public string Title { get; set; }
    public IFormFile? WebFile { get; set; }
    public IFormFile? MobileFile { get; set; }
    public string? Url { get; set; }
    public int Order { get; set; }
    [JsonIgnore] internal string ModifiedBy { get; set; }
}