using Identity.Data.Relational.Entities;
using Identity.Data.Relational.ValueObjects;
using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Interfaces;

public interface IAccountRepository : IGenericRepository<Account>
{
    public List<CountByGenderAndAccountType> GetGroupedAccountsByGenderAndType();
    List<AccountTypeCount> GetAcceleratePackageCountByAccountType(List<Guid> accountIds);
    List<ActivePassiveAccountCount> GetActivePassiveCountGroupByAccountType();
    public List<ActivePassiveAccountGenderCount> GetActivePassiveCountGroupByGender();
    public int GetActivePassiveAccountCountByDate(bool isActive, DateTime startDate, DateTime endDate);
    public List<MonthlyCountData> GetMonthlyCountsGroupedByGender(int year);
}