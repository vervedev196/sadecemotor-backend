using FluentValidation;

namespace Content.API.Features.Courses.GetCourse;

public class GetCourseRequestValidator : AbstractValidator<GetCourseRequest>
{
    public GetCourseRequestValidator()
    {
        RuleFor(p => p.CourseId).NotEqual(Guid.Empty);
    }
}