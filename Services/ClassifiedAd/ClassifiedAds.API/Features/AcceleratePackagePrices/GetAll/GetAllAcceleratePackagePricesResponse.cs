using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.AcceleratePackagePrices.GetAll;

public class GetAllAcceleratePackagePricesResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public List<string> Features { get; set; }
    public bool IsPopular { get; set; }
    public AcceleratePlace AcceleratePlace { get; set; }
    public Money MonthlyPrice { get; set; }
    public Money WeeklyPrice { get; set; }
}