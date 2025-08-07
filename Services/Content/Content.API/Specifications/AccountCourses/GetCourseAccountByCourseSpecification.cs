using Content.API.Data.Entities;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.AccountCourses;

public class GetCourseAccountByCourseSpecification : BaseSpecification<CourseAccount>
{
    public GetCourseAccountByCourseSpecification(Guid courseId, params string[] includes)
    {
        Criteria = courseAccount => courseAccount.CourseId == courseId && courseAccount.Status == CourseAccountStatusType.Active;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}