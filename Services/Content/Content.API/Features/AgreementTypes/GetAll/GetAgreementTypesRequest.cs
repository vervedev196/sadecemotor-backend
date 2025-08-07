using Content.API.Features.Agreements.GetAll;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementTypes.GetAll;

public class GetAgreementTypesRequest : IRequest<Response<List<string>>>
{
    
}