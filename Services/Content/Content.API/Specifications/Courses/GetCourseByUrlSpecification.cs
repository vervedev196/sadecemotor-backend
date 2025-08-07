using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Courses;

public class GetCourseByUrlSpecification : BaseSpecification<Course>
{
    public GetCourseByUrlSpecification(string slug, params string[] includes)
    {
        Criteria = course => course.Slug == slug;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}