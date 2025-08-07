using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.Reports.GetActivePassiveAcceleratePackageGroupByDate;

public class GetActivePassiveAcceleratePackageGroupByDateResponse
{
    public int ActiveAcceleratePackageCount { get; set; }
    public int PassiveAcceleratePackageCount { get; set; }
    public DateTime IntervalStartDate { get; set; }
    public DateTime IntervalEndDate { get; set; }
}