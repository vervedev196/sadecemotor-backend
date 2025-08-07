using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Accounts;

public sealed class GetGenderCountsSpecification : BaseSpecification<Account>
{
    public GetGenderCountsSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<Account>(true);
        ApplyNoTrack(true);
        ApplyOrderByDescending(account => account.CreatedUtc);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public void ApplyWeeklyFilter(int weeksAgo = 0)
    {
        var startOfWeek = GetStartOfWeek(weeksAgo);
        var endOfWeek = startOfWeek.AddDays(6);

        Criteria = Criteria.And(account => account.CreatedUtc >= startOfWeek && account.CreatedUtc <= endOfWeek);
    }

    public void ApplyMonthlyFilter(int monthsAgo = 0)
    {
        var startOfMonth = GetStartOfMonth(monthsAgo);
        var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

        Criteria = Criteria.And(account => account.CreatedUtc >= startOfMonth && account.CreatedUtc <= endOfMonth);
    }

    private static DateTime GetStartOfWeek(int weeksAgo = 0)
    {
        var today = DateTime.UtcNow.AddDays(-7 * weeksAgo);
        var daysToMonday = today.DayOfWeek - DayOfWeek.Monday;
        if (daysToMonday < 0) daysToMonday += 7;
        return today.AddDays(-daysToMonday).Date;
    }

    private static DateTime GetStartOfMonth(int monthsAgo = 0)
    {
        var today = DateTime.UtcNow.AddMonths(-monthsAgo);
        return new DateTime(today.Year, today.Month, 1);
    }

    public void ApplyGenderFilter(GenderType gender)
    {
        Criteria = Criteria.And(account => account.Gender == gender);
    }

    public void ApplyTotalFilter()
    {
        Criteria = Criteria.And(account => true);
    }
}