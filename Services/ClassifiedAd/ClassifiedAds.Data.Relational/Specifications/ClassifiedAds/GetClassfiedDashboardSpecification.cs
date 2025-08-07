using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetClassfiedDashboardSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassfiedDashboardSpecification(int? weeksAgo = null)
    {
        Criteria = PredicateBuilder.New<ClassifiedAd>(true);

        if (weeksAgo.HasValue)
        {
            var startOfWeek = GetStartOfWeek(weeksAgo.Value);
            var endOfWeek = startOfWeek.AddDays(6);

            Criteria = Criteria.And(ad => ad.CreatedUtc >= startOfWeek && ad.CreatedUtc <= endOfWeek);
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