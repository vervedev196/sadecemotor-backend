using FluentValidation;

namespace Content.API.Features.BlogContents.Delete;

public class DeleteBlogContentRequestValidator : AbstractValidator<DeleteBlogContentRequest>
{
    public DeleteBlogContentRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}