using Content.API.Data.Entities;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Courses;

public class GetSimilarCoursesSpecification : BaseSpecification<Course>
{
    public GetSimilarCoursesSpecification(Guid similarReferenceId, CourseType courseType, int pageIndex, int pageSize,
        params string[] includes)
    {
        Criteria = course => course.CourseStatus == CourseStatusType.Active && course.CourseType == courseType &&
                             course.CourseId != similarReferenceId;

        ApplyPaging(pageIndex, pageSize);
        ApplyOrderByDescending(o => o.CreatedUtc);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}