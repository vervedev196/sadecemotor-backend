using System.Linq.Expressions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Repositories;

public class ClassifiedAdAcceleratePackageRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, ClassifiedAdAcceleratePackage>(dbContext), IClassifiedAdAcceleratePackageRepository
{
    public List<ActivePassiveAcceleratePackageGroupByDate> GetAcceleratePackagesGroupByDate(DateGroupType dateGroupType, DateTime? startDate, DateTime? endDate)
    {
        var activeAcceleratePackages = new List<ActivePassiveAcceleratePackageGroupByDate>();
        var passiveAcceleratePackages = new List<ActivePassiveAcceleratePackageGroupByDate>();

        var status = new List<ClassifiedAdAcceleratePackageStatus>()
        {
            ClassifiedAdAcceleratePackageStatus.Active,
            ClassifiedAdAcceleratePackageStatus.Ended
        };

        Expression<Func<ClassifiedAdAcceleratePackage, bool>>? activeExpression = PredicateBuilder.New<ClassifiedAdAcceleratePackage>(x => status.Contains(x.Status));
        Expression<Func<ClassifiedAdAcceleratePackage, bool>>? passiveExpression = PredicateBuilder.New<ClassifiedAdAcceleratePackage>(x => status.Contains(x.Status));
        if (startDate.HasValue)
        {
            startDate = startDate.Value.Date;
            activeExpression = activeExpression.And(x => x.StartDate >= startDate);
            passiveExpression = passiveExpression.And(x => x.EndDate >= startDate);
        }
        if (endDate.HasValue)
        {
            endDate = endDate.Value.Date.AddDays(1).AddSeconds(-1);
            activeExpression = activeExpression.And(x => x.StartDate <= endDate);
            passiveExpression = passiveExpression.And(x => x.EndDate <= endDate);
        }

        var activeQuery = dbContext.ClassifiedAdAcceleratePackages.Where(activeExpression);
        var passiveQuery = dbContext.ClassifiedAdAcceleratePackages.Where(passiveExpression);

        if (dateGroupType == DateGroupType.Month)
        {
            activeAcceleratePackages = activeQuery.GroupBy(caap => new { Month = caap.StartDate.Month, Year = caap.StartDate.Year })
                .Select(grouped => new ActivePassiveAcceleratePackageGroupByDate(grouped.Count(), 0, 0, 0, grouped.Key.Month, grouped.Key.Year)).ToList();

            passiveAcceleratePackages = passiveQuery.GroupBy(caap => new { Month = caap.EndDate.Month, Year = caap.EndDate.Year })
                .Select(grouped => new ActivePassiveAcceleratePackageGroupByDate(0, grouped.Count(), 0, 0, grouped.Key.Month, grouped.Key.Year)).ToList();
        }
        else if (dateGroupType == DateGroupType.Week)
        {
            activeAcceleratePackages = activeQuery.GroupBy(caap => new { Week = dbContext.DatePart("week", caap.StartDate), Year = caap.StartDate.Year })
                .Select(grouped => new ActivePassiveAcceleratePackageGroupByDate(grouped.Count(), 0, 0, (int)grouped.Key.Week, 0, (int)grouped.Key.Year)).ToList();

            passiveAcceleratePackages = passiveQuery.GroupBy(caap => new { Week = dbContext.DatePart("week", caap.EndDate), Year = caap.EndDate.Year })
                .Select(grouped => new ActivePassiveAcceleratePackageGroupByDate(0, grouped.Count(), 0, (int)grouped.Key.Week, 0, (int)grouped.Key.Year)).ToList();
        }
        else if (dateGroupType == DateGroupType.Day)
        {
            activeAcceleratePackages = activeQuery.GroupBy(caap => new { Day = caap.StartDate.Day, Month = caap.StartDate.Month, Year = caap.StartDate.Year })
                .Select(grouped => new ActivePassiveAcceleratePackageGroupByDate(grouped.Count(), 0, grouped.Key.Day, 0, grouped.Key.Month, grouped.Key.Year)).ToList();

            passiveAcceleratePackages = passiveQuery.GroupBy(caap => new { Day = caap.EndDate.Day, Month = caap.EndDate.Month, Year = caap.EndDate.Year })
                .Select(grouped => new ActivePassiveAcceleratePackageGroupByDate(0, grouped.Count(), grouped.Key.Day, 0, grouped.Key.Month, grouped.Key.Year)).ToList();
        }


        var response = new List<ActivePassiveAcceleratePackageGroupByDate>();
        activeAcceleratePackages.ForEach(singleAccelatePackage => { response.Add(new ActivePassiveAcceleratePackageGroupByDate(singleAccelatePackage.ActiveCount, singleAccelatePackage.PassiveCount, singleAccelatePackage.Day, singleAccelatePackage.Week, singleAccelatePackage.Month, singleAccelatePackage.Year)); });

        foreach (var singleAccelatePackage in passiveAcceleratePackages)
        {
            var index = response.FindIndex(resp => resp.Day == singleAccelatePackage.Day && resp.Week == singleAccelatePackage.Week && resp.Month == singleAccelatePackage.Month && resp.Year == singleAccelatePackage.Year);
            if (index > -1)
            {
                response[index].PassiveCount = singleAccelatePackage.PassiveCount;
            }
            else
            {
                response.Add(new ActivePassiveAcceleratePackageGroupByDate(singleAccelatePackage.ActiveCount, singleAccelatePackage.PassiveCount, singleAccelatePackage.Day, singleAccelatePackage.Week, singleAccelatePackage.Month, singleAccelatePackage.Year));
            }
        }

        return response;
    }
}