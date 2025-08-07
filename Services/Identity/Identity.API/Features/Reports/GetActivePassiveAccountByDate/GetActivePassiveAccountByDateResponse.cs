namespace Identity.API.Features.Reports.GetActivePassiveAccountByDate;

public class GetActivePassiveAccountByDateResponse(int activeCount, int passiveCount)
{
    public int ActiveCount { get; set; } = activeCount;
    public int PassiveCount { get; set; } = passiveCount;
}