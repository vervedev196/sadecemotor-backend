using Content.API.Data.Entities;
using Content.API.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.AccountCourses;

public class GetCoursesByAccountSpecification : BaseSpecification<CourseAccount>
{
    public GetCoursesByAccountSpecification(Guid accountId, List<CourseType>? courseType, bool? isEnded,
        bool? isCertificated,
        params string[] includes)
    {
        Criteria = courseAccount => courseAccount.AccountId == accountId && courseAccount.Status == CourseAccountStatusType.Active;

        if (courseType?.Count > 0)
        {
            Criteria = Criteria.And(course => courseType.Contains(course.Course.CourseType));
        }

        if (isEnded.HasValue)
        {
            Criteria = Criteria.And(course => isEnded.Value ? course.Course.StartDate < DateTime.UtcNow : course.Course.StartDate >= DateTime.UtcNow);
        }

        if (isCertificated.HasValue && isCertificated.Value)
        {
            Criteria = Criteria.And(course => course.Course.IsCertificated);
        }

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}