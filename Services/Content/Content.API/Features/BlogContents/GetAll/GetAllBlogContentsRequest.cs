using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.GetAll;

public class GetAllBlogContentsRequest : IRequest<PagedResponse<GetAllBlogContentsResponse>>
{
    public Guid? ReferenceContentId { get; set; }
    public string? CategorySlug { get; set; }
    public Guid? CategoryId { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public ContentOrderType Order { get; set; }
}