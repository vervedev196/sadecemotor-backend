using FluentValidation;

namespace Content.API.Features.Courses.SetLastVideoPosition;

public class SetLastVideoPositionRequestValidator : AbstractValidator<SetLastVideoPositionRequest>
{
    public SetLastVideoPositionRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.CourseAccountId).NotEmpty();
        RuleFor(x => x.LessonId).NotEmpty();
        RuleFor(x => x.Time).NotNull();
    }
}