using FluentValidation;

namespace Content.API.Features.Sliders.Create;

public class CreateSliderRequestValidator : AbstractValidator<CreateSliderRequest>
{
    public CreateSliderRequestValidator()
    {
        RuleFor(x => x.SliderPosition).IsInEnum();
        RuleFor(x => x.Title).NotEmpty();
        RuleFor(x => x.WebFile).NotEmpty();
        RuleFor(x => x.MobileFile).NotEmpty();
        RuleFor(x => x.Order).GreaterThan(0).NotEmpty();
    }
}