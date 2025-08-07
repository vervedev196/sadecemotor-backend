using FluentValidation;

namespace Content.API.Features.QuestionAndAnswers.GetAll;

public class GetAllQuestionAndAnswersRequestValidator : AbstractValidator<GetAllQuestionAndAnswersRequest>
{
    public GetAllQuestionAndAnswersRequestValidator()
    {
    }
}