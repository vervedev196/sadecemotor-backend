using FluentValidation;

namespace Content.API.Features.Courses.GetById;

public class GetCourseByIdRequestValidator : AbstractValidator<GetCourseByIdRequest>
{
    public GetCourseByIdRequestValidator()
    {
        RuleFor(x => x.CourseId).NotEmpty().When(w => w.Slug == null);
        RuleFor(x => x.Slug).NotNull().NotEmpty().When(w => w.CourseId == null || w.CourseId == Guid.Empty);
    }
}