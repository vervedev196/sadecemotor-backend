using ClassifiedAds.API.Constants;

namespace ClassifiedAds.API.Features.Sitemaps.Get;

public class GetSitemapDataResponse
{
    public SitemapModuleType Module { get; set; }
    public List<string>? Slugs { get; set; }
    public int? Page { get; set; }
    public int? TotalPageCount { get; set; }
}