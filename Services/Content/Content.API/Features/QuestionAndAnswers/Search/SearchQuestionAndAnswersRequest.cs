using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.QuestionAndAnswers.Search;

public class SearchQuestionAndAnswersRequest(string? searchTerm, QuestionAnswerStatusType? status, QuestionAnswerModuleType? moduleType, int? order , int pageIndex, int pageSize) : IRequest<PagedResponse<SearchQuestionAndAnswersResponse>>
{
    public string? SearchTerm { get; set; } = searchTerm;
    public QuestionAnswerStatusType? Status { get; set; } = status;

    public int? ListingOrder { get; set; } = order;
    public QuestionAnswerModuleType? ModuleType { get; set; } = moduleType;
    public int PageIndex { get; set; } = pageIndex;
    public int PageSize { get; set; } = pageSize;
}