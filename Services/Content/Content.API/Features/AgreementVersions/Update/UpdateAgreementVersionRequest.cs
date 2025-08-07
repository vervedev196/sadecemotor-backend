using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.AgreementVersions.Update;

public class UpdateAgreementVersionRequest : IRequest
{
    [JsonIgnore] public Guid AgreementVersionId { get; set; }
    public string Content { get; set; }
    public AgreementStatusType Status { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}