using FluentValidation;

namespace Content.API.Features.Courses.RemoveImage;

public class RemoveCourseImageRequestValidator : AbstractValidator<RemoveCourseImageRequest>
{
    public RemoveCourseImageRequestValidator()
    {
        RuleFor(p => p.CourseId).NotEqual(Guid.Empty);
    }
}