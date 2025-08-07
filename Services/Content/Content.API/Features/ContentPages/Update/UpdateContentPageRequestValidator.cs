using Content.API.Data.Entities;
using FluentValidation;

namespace Content.API.Features.ContentPages.Update;

public class UpdateContentPageRequestValidator : AbstractValidator<ContentPage>
{
    public UpdateContentPageRequestValidator()
    {
        RuleFor(p => p.PageType).IsInEnum();
        RuleFor(p => p.Status).IsInEnum();
        RuleFor(p => p.LongDesription).NotEmpty().NotNull();
        RuleFor(p => p.Slug).NotEmpty().NotNull();
    }
}