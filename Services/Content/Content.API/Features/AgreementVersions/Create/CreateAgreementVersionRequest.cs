using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementVersions.Create;

public class CreateAgreementVersionRequest : IRequest<Response<CreateAgreementVersionResponse>>
{
    public AgreementType AgreementType { get; set; }
    public AgreementStatusType Status { get; set; }
    public string Content { get; set; }
    [JsonIgnore] public string CreatedBy { get; set; }
}