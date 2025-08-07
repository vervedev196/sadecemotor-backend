namespace ClassifiedAds.Data.Relational.ValueObjects;

public class ActivePassiveAcceleratePackageGroupByDate(int activeCount, int passiveCount, int day, int week, int month, int year)
{
    public int ActiveCount { get; } = activeCount;
    public int PassiveCount { get; set; } = passiveCount;
    public int Day { get; } = day;
    public int Week { get; } = week;
    public int Month { get; } = month;
    public int Year { get; } = year;
}