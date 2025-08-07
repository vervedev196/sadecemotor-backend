using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class ClassifiedAdPriceHistory
{
    [Date(Name = "date")] public DateTime Date { get; set; }

    [Number(NumberType.Double, Name = "price")]
    public decimal Price { get; set; }

    [PropertyName("currency")] public string? Currency { get; set; }

    [Number(NumberType.Integer, Name = "change")]
    public ElasticClassifiedAdPriceChangeHistory Change { get; set; }
}