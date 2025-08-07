using MediatR;

namespace Content.API.Features.BlogCategories.Delete;

public class DeleteBlogCategoryRequest(Guid blogCategoryId) : IRequest
{
    public Guid Id { get; } = blogCategoryId;
}