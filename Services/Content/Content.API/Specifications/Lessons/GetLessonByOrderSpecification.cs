using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Lessons;

public class GetLessonByOrderSpecification : BaseSpecification<Lesson>
{
    public GetLessonByOrderSpecification(Guid courseId, int order, params string[] includes)
    {
        Criteria = lesson => lesson.CourseId == courseId && 
                             lesson.Order == order;
            
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}