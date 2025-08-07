using FluentValidation;

namespace Content.API.Features.Sliders.GetAllSliderByPosition;

public class GetAllSliderByPositionRequestValidator : AbstractValidator<GetAllSliderByPositionRequest>
{
    public GetAllSliderByPositionRequestValidator()
    {
        RuleFor(x => x.SliderPosition).IsInEnum();
    }
}