using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Sliders.GetAllSliderByPosition;

public class GetAllSliderByPositionRequest(SliderPosition sliderPosition) : IRequest<Response<List<GetAllSliderByPositionResponse>>>
{
    public SliderPosition SliderPosition { get; } = sliderPosition;
}