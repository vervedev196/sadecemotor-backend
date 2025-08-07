using MediatR;

namespace Content.API.Features.BlogContents.Delete;

public class DeleteBlogContentRequest(Guid BlogContentId) : IRequest
{
    public Guid Id { get; } = BlogContentId;
}