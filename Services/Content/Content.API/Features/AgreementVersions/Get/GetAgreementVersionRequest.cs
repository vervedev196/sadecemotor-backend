using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementVersions.Get;

public class GetAgreementVersionRequest() : IRequest<Response<List<GetAgreementVersionResponse>>>
{
    [JsonIgnore] public Guid AgreementVersionId { get; set; }
}