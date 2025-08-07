using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.BlogContents;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.GetContentOfDay;

public class GetContentOfDayRequestHandler(IBlogContentRepository blogContentRepository, IMapper mapper) : IRequestHandler<GetContentOfDayRequest, Response<GetContentOfDayResponse>>
{
    public Task<Response<GetContentOfDayResponse>> Handle(GetContentOfDayRequest request, CancellationToken cancellationToken)
    {
        var blogContentSpecification =
            new GetTodayBlogContentSpecification("Author", "BlogCategory");
        
        var blogContent = blogContentRepository.Get(blogContentSpecification);

        var result = mapper.Map<GetContentOfDayResponse>(blogContent);
        var response = new Response<GetContentOfDayResponse>(result);

        return Task.FromResult(response);
    }
}