using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.ValueObjects;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Identity.Data.Relational.Repositories;

public class AccountRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, Account>(dbContext), IAccountRepository
{
    public List<CountByGenderAndAccountType> GetGroupedAccountsByGenderAndType()
    {
        return dbContext.Accounts
            .GroupBy(account => new { account.Gender, account.AccountType })
            .Select(s => new CountByGenderAndAccountType(s.Key.Gender, s.Key.AccountType, s.Count()) { })
            .ToList();
    }

    public List<AccountTypeCount> GetAcceleratePackageCountByAccountType(List<Guid> accountIds)
    {
        return dbContext.Accounts
            .Where(account => accountIds.Contains(account.Id) && account.DeletedUtc == null)
            .GroupBy(account => account.AccountType)
            .Select(g => new AccountTypeCount(g.Key, g.Count()))
            .ToList();
    }

    public List<ActivePassiveAccountCount> GetActivePassiveCountGroupByAccountType()
    {
        return dbContext.Accounts
            .IgnoreQueryFilters()
            .GroupBy(account => new { account.AccountType, IsActive = account.DeletedUtc == null })
            .Select(s => new ActivePassiveAccountCount(s.Key.AccountType, s.Key.IsActive, s.Count()))
            .ToList();
    }

    public List<ActivePassiveAccountGenderCount> GetActivePassiveCountGroupByGender()
    {
        return dbContext.Accounts
            .IgnoreQueryFilters()
            .GroupBy(account => new { account.Gender, IsActive = account.DeletedUtc == null })
            .Select(s => new ActivePassiveAccountGenderCount(s.Key.Gender, s.Key.IsActive, s.Count()))
            .ToList();
    }

    public int GetActivePassiveAccountCountByDate(bool isActive, DateTime startDate, DateTime endDate)
    {
        return dbContext.Accounts
            .IgnoreQueryFilters()
            .Count(account => isActive
                ? (!account.DeletedUtc.HasValue && account.CreatedUtc.Date >= startDate.Date && account.CreatedUtc.Date <= endDate.Date.AddDays(1))
                : (account.DeletedUtc.HasValue && account.DeletedUtc.Value >= startDate.Date && account.DeletedUtc.Value <= endDate.Date.AddDays(1))
            );
    }

    public List<MonthlyCountData> GetMonthlyCountsGroupedByGender(int year)
    {
        return dbContext.Accounts
            .IgnoreQueryFilters()
            .Where(a => a.CreatedUtc.Year == year)
            .GroupBy(a => new { Month = a.CreatedUtc.Month, Gender = a.Gender })
            .Select(g => new MonthlyCountData(g.Key.Month, g.Key.Gender, g.Count()))
            .ToList();
    }
}