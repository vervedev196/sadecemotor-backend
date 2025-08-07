using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.AuthorApplications;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AuthorApplications.GetAll;

public class GelAllBecomeAuthorsRequestHandler(IAuthorApplicationRepository authorApplicationRepository, IMapper mapper) : IRequestHandler<GelAllBecomeAuthorsRequest, Response<List<GelAllBecomeAuthorsResponse>>>
{
    public Task<Response<List<GelAllBecomeAuthorsResponse>>> Handle(GelAllBecomeAuthorsRequest request, CancellationToken cancellationToken)
    {
        var applicationsSpecification = new GetAllAuthorApplicationsSpecification(request.Email, request.Status, request.StartDate, request.EndDate, request.PageIndex - 1, request.PageSize);
        var applications = authorApplicationRepository.GetAll(applicationsSpecification);
        

        var result = mapper.Map<List<GelAllBecomeAuthorsResponse>>(applications);
        var response = new Response<List<GelAllBecomeAuthorsResponse>>(result);
        return Task.FromResult(response);
    }
}