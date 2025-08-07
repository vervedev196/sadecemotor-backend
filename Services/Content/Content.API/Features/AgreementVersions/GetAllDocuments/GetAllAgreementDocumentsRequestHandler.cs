using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.Agreements;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementVersions.GetAllDocuments;

public class GetAllAgreementDocumentsRequestHandler(IAgreementVersionRepository agreementVersionRepository, IMapper mapper) : IRequestHandler<GetAllAgreementDocumentsRequest, PagedResponse<GetAllAgreementDocumentsResponse>>
{
    public Task<PagedResponse<GetAllAgreementDocumentsResponse>> Handle(GetAllAgreementDocumentsRequest request, CancellationToken cancellationToken)
    {
        var getAllAgreementVersionsSpecification = new GetAllAgreementVersionsSpecification(request.Status, request.PageIndex - 1, request.PageSize, "Agreement");
        var versions = agreementVersionRepository.GetAll(getAllAgreementVersionsSpecification);
        var count = agreementVersionRepository.Count(getAllAgreementVersionsSpecification);

        var result = mapper.Map<List<GetAllAgreementDocumentsResponse>>(versions);
        var response = new PagedResponse<GetAllAgreementDocumentsResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}