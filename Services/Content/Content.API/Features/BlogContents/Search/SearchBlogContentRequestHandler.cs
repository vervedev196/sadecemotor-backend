using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.BlogContents;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.Search;

public class SearchBlogContentRequestHandler(IBlogContentRepository blogContentRepository, IMapper mapper) : IRequestHandler<SearchBlogContentRequest, PagedResponse<SearchBlogContentResponse>>
{
    public Task<PagedResponse<SearchBlogContentResponse>> Handle(SearchBlogContentRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var searchBlogContentsSpecification = new SearchBlogContentsSpecification(request.SearchTerm, request.BlogCategoryId, request.Status, request.AuthorId, pageIndex, request.PageSize, "Author", "BlogCategory");
        var blogContents = blogContentRepository.GetAll(searchBlogContentsSpecification);
        var count = blogContentRepository.Count(searchBlogContentsSpecification);

        var result = mapper.Map<List<SearchBlogContentResponse>>(blogContents);
        var response = new PagedResponse<SearchBlogContentResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}