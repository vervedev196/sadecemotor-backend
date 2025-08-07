using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.Search;

public class SearchBlogContentRequest : IRequest<PagedResponse<SearchBlogContentResponse>>
{
    public string? SearchTerm { get; set; }
    public BlogContentStatusType? Status { get; set; }
    public Guid? BlogCategoryId { get; set; }
    public Guid? AuthorId { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}