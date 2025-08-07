namespace ClassifiedAds.Data.ElasticSearch.Abstractions;

public class BaseSearchModel
{
    public int Size { get; set; }
    public int From { get; set; }
    public Dictionary<string, string> Fields { get; set; }
}