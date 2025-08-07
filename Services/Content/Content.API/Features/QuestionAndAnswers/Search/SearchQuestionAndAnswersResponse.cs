using Content.API.Enums;

namespace Content.API.Features.QuestionAndAnswers.Search;

public class SearchQuestionAndAnswersResponse
{
    public Guid Id { get; set; }
    public string Question { get; set; }
    public string Answer { get; set; }
    public int ListingOrder { get; set; }
    public QuestionAnswerStatusType Status { get; set; }
    public QuestionAnswerModuleType ModuleType { get; set; }
}