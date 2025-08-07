using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementVersions.GetLastVersionByType;

public class GetLastVersionByTypeAgreementVersionRequest() : IRequest<Response<GetLastVersionByTypeAgreementVersionResponse>>
{
    [JsonIgnore] public AgreementType AgreementType { get; set; }
}