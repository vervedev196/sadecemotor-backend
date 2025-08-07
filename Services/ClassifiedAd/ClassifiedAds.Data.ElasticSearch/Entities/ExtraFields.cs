using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class ExtraFields
{
    [Number(NumberType.Integer, Name = "kilometer")]
    public int? Kilometer { get; set; }
    [Number(NumberType.Integer, Name = "year")]
    public int? Year { get; set; }
}