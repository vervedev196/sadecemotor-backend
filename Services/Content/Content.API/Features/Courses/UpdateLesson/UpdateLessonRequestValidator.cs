using Content.API.Data.Entities;
using FluentValidation;

namespace Content.API.Features.Courses.UpdateLesson;

public class UpdateLessonRequestValidator : AbstractValidator<Lesson>
{
    public UpdateLessonRequestValidator()
    {
        RuleFor(p => p.LessonId).NotEqual(Guid.Empty);
        RuleFor(p => p.Status).IsInEnum();
        RuleFor(p => p.Title).NotEmpty().NotNull();
    }
}