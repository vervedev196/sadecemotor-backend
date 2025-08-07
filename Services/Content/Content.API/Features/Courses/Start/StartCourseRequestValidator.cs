using FluentValidation;

namespace Content.API.Features.Courses.Start;

public class StartCourseRequestValidator : AbstractValidator<StartCourseRequest>
{
    public StartCourseRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.CourseId).NotEmpty();
    }
}