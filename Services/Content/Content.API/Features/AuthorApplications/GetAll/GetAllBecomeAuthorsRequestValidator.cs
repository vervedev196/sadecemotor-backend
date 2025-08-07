using FluentValidation;

namespace Content.API.Features.AuthorApplications.GetAll;

public class GetAllBecomeAuthorsRequestValidator : AbstractValidator<GelAllBecomeAuthorsRequest>
{
    public GetAllBecomeAuthorsRequestValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1);
    }
}