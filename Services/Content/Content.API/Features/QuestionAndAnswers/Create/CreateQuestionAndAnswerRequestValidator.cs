using FluentValidation;

namespace Content.API.Features.QuestionAndAnswers.Create;

public class CreateQuestionAndAnswerRequestValidator : AbstractValidator<CreateQuestionAndAnswerRequest>
{
    public CreateQuestionAndAnswerRequestValidator()
    {
        RuleFor(request => request.Question).NotEmpty();
        RuleFor(request => request.Answer).NotEmpty();
        RuleFor(request => request.ShowOnHomepage).NotNull();
        RuleFor(request => request.ListingOrder).GreaterThanOrEqualTo(0);
        RuleFor(request => request.Status).IsInEnum();
    }
}