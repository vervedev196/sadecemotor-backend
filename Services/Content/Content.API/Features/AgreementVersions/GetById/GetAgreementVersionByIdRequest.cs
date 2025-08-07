using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementVersions.GetById;

public class GetAgreementVersionByIdRequest : IRequest<Response<GetAgreementVersionByIdResponse>>
{
    [JsonIgnore] public Guid AgreementVersionId { get; set; }
}