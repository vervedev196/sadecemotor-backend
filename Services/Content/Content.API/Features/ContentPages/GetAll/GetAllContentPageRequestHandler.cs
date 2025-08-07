using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.ContentPages;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.ContentPages.GetAll;

public class GetAllContentPageRequestHandler(IContentPageRepository contentPageRepository, IMapper mapper) : IRequestHandler<GetAllContentPageRequest, PagedResponse<GetAllContentPageResponse>>
{
    public Task<PagedResponse<GetAllContentPageResponse>> Handle(GetAllContentPageRequest request, CancellationToken cancellationToken)
    {
        var getContentPageByIdRequest = new GetAllContentPageSpecification(request.PageIndex - 1, request.PageSize);
        var contentPage = contentPageRepository.GetAll(getContentPageByIdRequest);
        var count = contentPageRepository.Count(getContentPageByIdRequest);

        var result = mapper.Map<List<GetAllContentPageResponse>>(contentPage);
        var response = new PagedResponse<GetAllContentPageResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}