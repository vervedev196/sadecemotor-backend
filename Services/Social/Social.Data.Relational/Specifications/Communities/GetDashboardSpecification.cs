using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Specifications.Communities;

public class GetDashboardSpecification : BaseSpecification<Community>
{
    public GetDashboardSpecification(int? weeksAgo = null)
    {
        Criteria = PredicateBuilder.New<Community>(true);

        if (weeksAgo.HasValue)
        {
            var startOfWeek = GetStartOfWeek(weeksAgo.Value);
            var endOfWeek = startOfWeek.AddDays(6);

            Criteria = Criteria.And(c => c.CreatedUtc >= startOfWeek && c.CreatedUtc <= endOfWeek);
        }
    }

    private static DateTime GetStartOfWeek(int weeksAgo = 0)
    {
        var today = DateTime.UtcNow.AddDays(-7 * weeksAgo);
        var daysToMonday = today.DayOfWeek - DayOfWeek.Monday;
        if (daysToMonday < 0) daysToMonday += 7;
        return today.AddDays(-daysToMonday).Date;
    }
}