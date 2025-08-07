using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementVersions.GetAll;

public class GetAllAgreementVersionsRequest() : IRequest<Response<List<GetAllAgreementVersionsResponse>>>
{
    [JsonIgnore] public Guid AgreementId { get; set; }
}