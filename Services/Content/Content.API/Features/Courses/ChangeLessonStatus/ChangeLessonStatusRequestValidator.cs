using FluentValidation;

namespace Content.API.Features.Courses.ChangeLessonStatus;

public class ChangeLessonStatusRequestValidator : AbstractValidator<ChangeLessonStatusRequest>
{
    public ChangeLessonStatusRequestValidator()
    {
        RuleFor(p => p.LessonId).NotEqual(Guid.Empty);
        RuleFor(p => p.Status).IsInEnum();
    }
}