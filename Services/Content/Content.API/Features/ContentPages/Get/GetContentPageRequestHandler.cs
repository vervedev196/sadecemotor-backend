using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.ContentPages;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.ContentPages.Get;

public class GetContentPageRequestHandler(IContentPageRepository contentPageRepository, IMapper mapper) : IRequestHandler<GetContentPageRequest, Response<GetContentPageResponse>>
{
    public Task<Response<GetContentPageResponse>> Handle(GetContentPageRequest request, CancellationToken cancellationToken)
    {
        var getContentPageByIdRequest = new GetContentPageByContentPageIdSpecification(request.ContentPageId);
        var contentPage = contentPageRepository.Get(getContentPageByIdRequest);

        if (contentPage == null)
        {
            throw new ContentPageNotFoundException(ErrorMessages.ContentPageFound);
        }

        var result = mapper.Map<GetContentPageResponse>(contentPage);
        var response = new Response<GetContentPageResponse>(result);

        return Task.FromResult(response);
    }
}