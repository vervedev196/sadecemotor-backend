using FluentValidation;

namespace Content.API.Features.Sliders.Update;

public class UpdateSliderRequestValidator : AbstractValidator<UpdateSliderRequest>
{
    public UpdateSliderRequestValidator()
    {
        RuleFor(request => request.SliderPosition).IsInEnum();
        RuleFor(request => request.Title).NotEmpty();
        RuleFor(request => request.Order).GreaterThan(0);
    }
}