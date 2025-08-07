using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.Certificates;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Certificates.GetAll;

public class GetAllCertificatesRequestHandler(ICertificateRepository certificateRepository, IMapper mapper) : IRequestHandler<GetAllCertificatesRequest, PagedResponse<GetAllCertificatesResponse>>
{
    public Task<PagedResponse<GetAllCertificatesResponse>> Handle(GetAllCertificatesRequest request, CancellationToken cancellationToken)
    {
        var specification = new GetAllCertificatesSpecification(request.PageIndex -1, request.PageSize, "Course");
        var certificates = certificateRepository.GetAll(specification).AsEnumerable();
        var count = certificateRepository.Count(specification);
        var result = mapper.Map<List<GetAllCertificatesResponse>>(certificates);
        var response = new PagedResponse<GetAllCertificatesResponse>(result, (int)count, request.PageIndex, request.PageSize);
        return Task.FromResult(response);
    }
}