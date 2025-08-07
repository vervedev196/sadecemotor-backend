using FluentValidation;

namespace Content.API.Features.QuestionAndAnswers.Update;

public class UpdateQuestionAndAnswerRequestValidator : AbstractValidator<UpdateQuestionAndAnswerRequest>
{
    public UpdateQuestionAndAnswerRequestValidator()
    {
        RuleFor(request => request.Question).NotEmpty();
        RuleFor(request => request.Answer).NotEmpty();
        RuleFor(request => request.ListingOrder).NotEmpty();
        RuleFor(request => request.Status).IsInEnum();
    }
}