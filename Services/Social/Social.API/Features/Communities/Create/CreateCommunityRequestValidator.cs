using FluentValidation;

namespace Social.API.Features.Communities.Create;

public class CreateCommunityRequestValidator : AbstractValidator<CreateCommunityRequest>
{
    public CreateCommunityRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MinimumLength(2).MaximumLength(100);
        RuleFor(request => request.Description).NotEmpty().MinimumLength(10).MaximumLength(340);
        RuleFor(request => request.Type).IsInEnum();
    }
}