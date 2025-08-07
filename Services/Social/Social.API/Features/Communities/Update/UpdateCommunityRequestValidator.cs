using FluentValidation;

namespace Social.API.Features.Communities.Update;

public class UpdateCommunityRequestValidator : AbstractValidator<UpdateCommunityRequest>
{
    public UpdateCommunityRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MinimumLength(2).MaximumLength(100);
        RuleFor(request => request.Description).NotEmpty().MinimumLength(10).MaximumLength(340);
        RuleFor(request => request.Type).IsInEnum();
    }
}