using FluentValidation;

namespace Content.API.Features.ContentPages.Create;

public class CreateContentPageRequestValidator : AbstractValidator<CreateContentPageRequest>
{
    public CreateContentPageRequestValidator()
    {
        RuleFor(p => p.PageType).IsInEnum();
        RuleFor(p => p.Status).IsInEnum();
        RuleFor(p => p.LongDesription).NotEmpty().NotNull();
        RuleFor(p => p.Slug).NotEmpty().NotNull();
    }
}