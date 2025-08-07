using FluentValidation;

namespace Social.API.Features.Communities.ChangeDescription;

public class ChangeDescriptionRequestValidator : AbstractValidator<ChangeDescriptionRequest>
{
    public ChangeDescriptionRequestValidator()
    {
        RuleFor(request => request.Description).NotEmpty();
    }
}