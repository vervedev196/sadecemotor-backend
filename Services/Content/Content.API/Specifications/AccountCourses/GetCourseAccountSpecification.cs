using Content.API.Data.Entities;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.AccountCourses;

public class GetCourseAccountSpecification : BaseSpecification<CourseAccount>
{
    public GetCourseAccountSpecification(Guid accountId, Guid courseId, params string[] includes)
    {
        Criteria = courseAccount => courseAccount.AccountId == accountId && courseAccount.CourseId == courseId && courseAccount.Status == CourseAccountStatusType.Active;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public GetCourseAccountSpecification(Guid courseAccountId, params string[] includes)
    {
        Criteria = courseAccount => courseAccount.CourseAccountId == courseAccountId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}