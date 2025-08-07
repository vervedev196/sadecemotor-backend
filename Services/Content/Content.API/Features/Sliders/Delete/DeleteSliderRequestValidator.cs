using FluentValidation;

namespace Content.API.Features.Sliders.Delete;

public class DeleteSliderRequestValidator : AbstractValidator<DeleteSliderRequest>
{
    public DeleteSliderRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}