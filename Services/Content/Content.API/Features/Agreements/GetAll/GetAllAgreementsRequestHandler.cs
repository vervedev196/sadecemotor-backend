using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.Agreements;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Agreements.GetAll;

public class GetAllAgreementsRequestHandler(IAgreementRepository agreementRepository, IMapper mapper) : IRequestHandler<GetAllAgreementsRequest, Response<List<GetAllAgreementsResponse>>>
{
    public Task<Response<List<GetAllAgreementsResponse>>> Handle(GetAllAgreementsRequest request, CancellationToken cancellationToken)
    {
        var agreementsSpecification = new GetAllAgreementsSpecification();
        var agreementModels = agreementRepository.GetAll(agreementsSpecification);

        var result = mapper.Map<List<GetAllAgreementsResponse>>(agreementModels);
        var response = new Response<List<GetAllAgreementsResponse>>(result);

        return Task.FromResult(response);
    }
}