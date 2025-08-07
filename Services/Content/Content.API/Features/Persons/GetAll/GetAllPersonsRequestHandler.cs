using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.Persons;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Persons.GetAll; 

public class GetAllPersonsRequestHandler(IPersonRepository personRepository, IMapper mapper) : IRequestHandler<GetAllPersonsRequest, PagedResponse<GetAllPersonsResponse>>
{
    public Task<PagedResponse<GetAllPersonsResponse>> Handle(GetAllPersonsRequest request, CancellationToken cancellationToken)
    {
        var getAllPersonsSpecification =
            new GetAllPersonsSpecification(request.SearchTerm, request.PageIndex - 1, request.PageSize);

        var brandModels = personRepository.GetAll(getAllPersonsSpecification);
        var totalCount = personRepository.Count(getAllPersonsSpecification);
        var result = mapper.Map<List<GetAllPersonsResponse>>(brandModels);
        var response = new PagedResponse<GetAllPersonsResponse>(result, totalCount, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}