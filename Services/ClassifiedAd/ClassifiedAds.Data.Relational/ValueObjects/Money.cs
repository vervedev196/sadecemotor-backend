namespace ClassifiedAds.Data.Relational.ValueObjects;

public record Money
{
    public decimal Amount { get; init; }
    public string Currency { get; } = "TL";
    
    public Money(decimal amount)
    {
        Amount = amount;
    }
    
    public override string ToString()
    {
        return $"{Amount} {Currency}";
    }
}