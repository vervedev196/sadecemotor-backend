using ClassifiedAds.Data.Relational.ValueObjects;

namespace ClassifiedAds.API.Features.Payment.PaymentSummary;

public class PaymentSummaryResponse
{
    public Guid ListingId { get; set; }
    public int ListingNumber { get; set; }
    public Money TotalAmount { get; set; }
    public List<PaymentSummaryItem> Items { get; set; }
}

public class PaymentSummaryItem
{
    public Guid? ListingAcceleratePackageId { get; set; }
    public string Name { get; set; }
    public Money Price { get; set; }
}