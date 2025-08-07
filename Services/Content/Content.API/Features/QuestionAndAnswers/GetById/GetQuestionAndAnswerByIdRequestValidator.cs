using FluentValidation;

namespace Content.API.Features.QuestionAndAnswers.GetById;

public class GetQuestionAndAnswerByIdRequestValidator : AbstractValidator<GetQuestionAndAnswerByIdRequest>
{
    public GetQuestionAndAnswerByIdRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.NewGuid());
    }
}