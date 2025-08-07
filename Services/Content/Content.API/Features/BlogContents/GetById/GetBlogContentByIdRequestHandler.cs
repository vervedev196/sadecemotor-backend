using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Exceptions;
using Content.API.Specifications.BlogContents;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.GetById;

public class GetBlogContentByIdRequestHandler(IBlogContentRepository blogContentRepository, IMapper mapper) : IRequestHandler<GetBlogContentByIdRequest, Response<GetBlogContentByIdResponse>>
{
    public Task<Response<GetBlogContentByIdResponse>> Handle(GetBlogContentByIdRequest request, CancellationToken cancellationToken)
    {
        var getBlogContentByIdSpecification = new GetBlogContentByIdSpecification(request.BlogContentId, null, "Author", "BlogCategory");
        var blogContent = blogContentRepository.Get(getBlogContentByIdSpecification);

        if (blogContent == null)
        {
            throw new BlogContentNotFoundException(ErrorMessages.BlogContentNotFound);
        }

        var result = mapper.Map<GetBlogContentByIdResponse>(blogContent);
        var response = new Response<GetBlogContentByIdResponse>(result);

        return Task.FromResult(response);
    }
}