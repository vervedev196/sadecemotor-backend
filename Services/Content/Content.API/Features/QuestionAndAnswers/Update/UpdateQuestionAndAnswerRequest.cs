using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.QuestionAndAnswers.Update;

public class UpdateQuestionAndAnswerRequest : IRequest
{
    [JsonIgnore] public Guid QuestionAndAnswerId { get; set; } 
    public string Question { get; set; }
    public string Answer { get; set; }
    public int ListingOrder { get; set; }
    public bool ShowOnHomepage { get; set; }
    public QuestionAnswerStatusType Status { get; set; }
    public QuestionAnswerModuleType ModuleType { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}