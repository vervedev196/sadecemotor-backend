using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.AcceleratePackagePrices.GetByClassifiedAd;

public class GetByClassifiedAdIdResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public List<string> Features { get; set; }
    public bool IsPopular { get; set; }
    public AcceleratePlace AcceleratePlace { get; set; }
    public Money MonthlyPrice { get; set; }
    public Money WeeklyPrice { get; set; }
    public int Order { get; set; }
    public bool Required { get; set; }
    public bool Selected { get; set; }
}