using FluentValidation;

namespace Content.API.Features.Courses.AddLesson;

public class AddLessonRequestValidator : AbstractValidator<AddLessonRequest>
{
    public AddLessonRequestValidator()
    {
        RuleFor(p => p.Status).IsInEnum();
        RuleFor(p => p.Title).NotEmpty().NotNull();
    }
}