using FluentValidation;

namespace Content.API.Features.BlogContents.Update;

public class UpdateBlogContentRequestValidator : AbstractValidator<UpdateBlogContentRequest>
{
    public UpdateBlogContentRequestValidator()
    {
        RuleFor(request => request.BlogCategoryId).NotEqual(Guid.Empty);
        RuleFor(request => request.Title).NotEmpty();
        RuleFor(request => request.Body).NotEmpty();
        RuleFor(request => request.ContentStatus).IsInEnum();
    }
}