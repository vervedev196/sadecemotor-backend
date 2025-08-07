using FluentValidation;

namespace Content.API.Features.BlogContents.GetById;

public class GetBlogContentByIdRequestValidator : AbstractValidator<GetBlogContentByIdRequest>
{
    public GetBlogContentByIdRequestValidator()
    {
        RuleFor(p => p.BlogContentId).NotEqual(Guid.Empty);
    }
}