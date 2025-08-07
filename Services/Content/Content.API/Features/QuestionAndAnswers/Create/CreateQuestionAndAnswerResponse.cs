using Content.API.Enums;

namespace Content.API.Features.QuestionAndAnswers.Create;

public class CreateQuestionAndAnswerResponse
{
    public Guid Id { get; set; }
    public string Question { get; set; }
    public string Answer { get; set; }
    public int ListingOrder { get; set; }
    public bool ShowOnHomePage { get; set; }
    public QuestionAnswerStatusType Status { get; set; }
    public QuestionAnswerModuleType ModuleType { get; set; }
}