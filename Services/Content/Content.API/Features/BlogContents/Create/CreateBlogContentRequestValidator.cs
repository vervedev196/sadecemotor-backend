using FluentValidation;

namespace Content.API.Features.BlogContents.Create;

public class CreateBlogContentRequestValidator : AbstractValidator<CreateBlogContentRequest>
{
    public CreateBlogContentRequestValidator()
    {
        RuleFor(request => request.BlogCategoryId).NotEqual(Guid.Empty);
        RuleFor(request => request.Title).NotEmpty();
        RuleFor(request => request.Body).NotEmpty();
        RuleFor(request => request.ContentStatus).IsInEnum();
    }
}