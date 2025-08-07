using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.ContactForms;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.ContactForms.GetAll;

public class GetAllContactFormRequestHandler(IContactFormRepository contactFormRepository, IMapper mapper) : IRequestHandler<GetAllContactFormRequest, PagedResponse<GetAllContactFormResponse>>
{
    public Task<PagedResponse<GetAllContactFormResponse>> Handle(GetAllContactFormRequest request, CancellationToken cancellationToken)
    {
        var getAllContactFormsSpecification = new GetAllContactFormsSpecification(request.SearchTerm, request.Type, request.Status, request.PageIndex - 1, request.PageSize);
        var contactForms = contactFormRepository.GetAll(getAllContactFormsSpecification);
        var count = contactFormRepository.Count(getAllContactFormsSpecification);

        var result = mapper.Map<List<GetAllContactFormResponse>>(contactForms);
        var response = new PagedResponse<GetAllContactFormResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}