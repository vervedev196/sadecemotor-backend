using FluentValidation;

namespace Content.API.Features.QuestionAndAnswers.Search;

public class SearchQuestionAndAnswersRequestValidator : AbstractValidator<SearchQuestionAndAnswersRequest>
{
    public SearchQuestionAndAnswersRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThan(0);
        RuleFor(request => request.PageSize).GreaterThan(0).LessThanOrEqualTo(100);
        RuleFor(request => request.Status).IsInEnum().When(request => request.Status.HasValue);
        RuleFor(request => request.ModuleType).IsInEnum().When(request => request.ModuleType.HasValue);
    }
}