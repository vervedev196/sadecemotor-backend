using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.AccountCourses;

public class GetPaymentPendingCourseAccountSpecification : BaseSpecification<CourseAccount>
{
    public GetPaymentPendingCourseAccountSpecification(Guid accountId, Guid courseId, params string[] includes)
    {
        Criteria = courseAccount => courseAccount.AccountId == accountId && courseAccount.CourseId == courseId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}