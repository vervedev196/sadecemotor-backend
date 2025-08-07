using Content.API.Enums;

namespace Content.API.Features.QuestionAndAnswers.GetById;

public class GetQuestionAndAnswerByIdResponse
{
    public Guid Id { get; set; }
    public string Question { get; set; }
    public string Answer { get; set; }
    public int ListingOrder { get; set; }
    public bool ShowOnHomepage { get; set; }
    public QuestionAnswerStatusType Status { get; set; }
    public QuestionAnswerModuleType ModuleType { get; set; }
}