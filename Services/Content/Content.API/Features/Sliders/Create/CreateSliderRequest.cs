using Content.API.Enums;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using MediatR;

namespace Content.API.Features.Sliders.Create;

public class CreateSliderRequest : LoggableRequest, IRequest<Response<CreateSliderResponse>>
{
    public SliderPosition SliderPosition { get; set; }
    public string Title { get; set; }
    public IFormFile WebFile { get; set; }
    public IFormFile MobileFile { get; set; }
    public string? Url { get; set; }
    public int Order { get; set; }
    internal string CreatedBy { get; set; }
    public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
}