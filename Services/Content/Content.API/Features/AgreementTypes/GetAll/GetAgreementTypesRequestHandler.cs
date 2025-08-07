using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementTypes.GetAll;

public class GetAgreementTypesRequestHandler() : IRequestHandler<GetAgreementTypesRequest, Response<List<string>>>
{
    public Task<Response<List<string>>> Handle(GetAgreementTypesRequest request, CancellationToken cancellationToken)
    {
        var response = new Response<List<string>>(Enum.GetNames(typeof(AgreementType)).ToList());

        return Task.FromResult(response);
    }
}