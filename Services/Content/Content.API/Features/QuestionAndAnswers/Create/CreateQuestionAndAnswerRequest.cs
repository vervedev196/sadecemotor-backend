using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.QuestionAndAnswers.Create;

public class CreateQuestionAndAnswerRequest : IRequest<Response<CreateQuestionAndAnswerResponse>>
{
    public string Question { get; set; }
    public string Answer { get; set; }
    public int ListingOrder { get; set; }
    public bool ShowOnHomepage { get; set; }
    public QuestionAnswerStatusType Status { get; set; }
    public QuestionAnswerModuleType ModuleType { get; set; }
    [JsonIgnore] public string CreatedBy { get; set; }
}