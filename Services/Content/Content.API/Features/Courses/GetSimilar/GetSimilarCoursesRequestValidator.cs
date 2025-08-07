using FluentValidation;

namespace Content.API.Features.Courses.GetSimilar;

public class GetSimilarCoursesRequestValidator : AbstractValidator<GetSimilarCoursesRequest>
{
    public GetSimilarCoursesRequestValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThan(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}