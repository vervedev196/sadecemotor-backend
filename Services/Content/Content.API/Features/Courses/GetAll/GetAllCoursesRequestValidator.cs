using FluentValidation;

namespace Content.API.Features.Courses.GetAll;

public class GetAllCoursesRequestValidator : AbstractValidator<GetAllCoursesRequest>
{
    public GetAllCoursesRequestValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThan(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}