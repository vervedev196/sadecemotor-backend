using FluentValidation;

namespace Content.API.Features.Courses.Search;

public class SearchCourseRequestValidator : AbstractValidator<SearchCourseRequest>
{
    public SearchCourseRequestValidator()
    {
        RuleFor(p => p.CourseType).IsInEnum().When(p => p.CourseType.HasValue);
        RuleFor(p => p.Status).IsInEnum().When(p => p.Status.HasValue);
    }
}