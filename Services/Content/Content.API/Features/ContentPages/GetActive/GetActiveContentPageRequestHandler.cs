using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.ContentPages;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.ContentPages.GetActive;

public class GetActiveContentPageRequestHandler(IContentPageRepository contentPageRepository, IMapper mapper) : IRequestHandler<GetActiveContentPageRequest, Response<GetActiveContentPageResponse>>
{
    public Task<Response<GetActiveContentPageResponse>> Handle(GetActiveContentPageRequest request, CancellationToken cancellationToken)
    {
        var getContentPageByIdRequest = new GetActiveContentPageByType(request.PageType);
        var contentPage = contentPageRepository.Get(getContentPageByIdRequest);

        if (contentPage == null)
        {
            throw new ContentPageNotFoundException(ErrorMessages.ContentPageFound);
        }

        var result = mapper.Map<GetActiveContentPageResponse>(contentPage);
        var response = new Response<GetActiveContentPageResponse>(result);

        return Task.FromResult(response);
    }
}