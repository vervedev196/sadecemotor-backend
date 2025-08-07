using FluentValidation;

namespace Content.API.Features.QuestionAndAnswers.Delete;

public class DeleteQuestionAndAnswerRequestValidator : AbstractValidator<DeleteQuestionAndAnswerRequest>
{
    public DeleteQuestionAndAnswerRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}