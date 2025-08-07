using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.Certificates;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Certificates.AccountCertificates;

public class GetAccountCertificatesRequestHandler(
    ICertificateRepository certificateRepository,
    IMapper mapper) : IRequestHandler<GetAccountCertificatesRequest, Response<List<GetAccountCertificatesResponse>>>
{
    public Task<Response<List<GetAccountCertificatesResponse>>> Handle(GetAccountCertificatesRequest request, CancellationToken cancellationToken)
    {
        var specification = new GetAccountCertificatesSpecification(request.AccountId, "Course");
        var certificates = certificateRepository.GetAll(specification).AsEnumerable();

        var result = mapper.Map<List<GetAccountCertificatesResponse>>(certificates);
        var response = new Response<List<GetAccountCertificatesResponse>>(result);
        return Task.FromResult(response);
    }
}