using FluentValidation;

namespace Content.API.Features.BlogContents.GetAll;

public class GetAllBlogContentsRequestValidator : AbstractValidator<GetAllBlogContentsRequest>
{
    public GetAllBlogContentsRequestValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThan(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}