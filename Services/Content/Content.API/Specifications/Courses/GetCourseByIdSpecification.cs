using Content.API.Data.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Courses;

public class GetCourseByIdSpecification : BaseSpecification<Course>
{
    public GetCourseByIdSpecification(Guid courseId, params string[] includes)
    {
        Criteria = course => course.CourseId == courseId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetCourseByIdSpecification(Guid? courseId, string? slug, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Course>(true);
        
        if (courseId.HasValue)
        {
            Criteria = Criteria.And(x => x.CourseId == courseId);
        }
        
        if (!string.IsNullOrEmpty(slug))
        {
            Criteria = Criteria.And(x => x.Slug == slug);
        }
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}