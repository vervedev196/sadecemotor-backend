using FluentValidation;

namespace Content.API.Features.QuestionAndAnswers.GetByType
{
    public class GetQuestionAndAnswerByTypeRequestValidator : AbstractValidator<GetQuestionAndAnswerByTypeRequest>
    {
        public GetQuestionAndAnswerByTypeRequestValidator()
        {
            RuleFor(request => request.ModuleType).IsInEnum();
        }
    }
}
