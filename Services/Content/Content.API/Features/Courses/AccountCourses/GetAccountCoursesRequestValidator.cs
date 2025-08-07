using FluentValidation;

namespace Content.API.Features.Courses.AccountCourses;

public class GetAccountCoursesRequestValidator : AbstractValidator<GetAccountCoursesRequest>
{
    public GetAccountCoursesRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
    }
}