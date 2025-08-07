using Identity.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Accounts;

public sealed class GetAccountCountsSpecification : BaseSpecification<Account>
{
    public GetAccountCountsSpecification(int? weeksAgo = null)
    {
        Criteria = PredicateBuilder.New<Account>(true);

        if (weeksAgo.HasValue)
        {
            var startOfWeek = GetStartOfWeek(weeksAgo.Value);
            var endOfWeek = startOfWeek.AddDays(6);

            Criteria = Criteria.And(account => account.CreatedUtc >= startOfWeek && account.CreatedUtc <= endOfWeek);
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