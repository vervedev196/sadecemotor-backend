using Content.API.Enums;
using Content.API.Features.QuestionAndAnswers.Create;
using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Agreements.Create;

public class CreateAgreementRequest : IRequest<Response<CreateAgreementResponse>>
{
    [JsonConverter(typeof(StringEnumConverter))]
    public AgreementType AgreementType { get; set; }
    public string Title { get; set; }
    [JsonIgnore] public string CreatedBy { get; set; }
}