using ClassifiedAds.API.Constants;

namespace ClassifiedAds.API.Features.Sitemaps.GetImages;

public class GetImagesSitemapDataResponse
{
    public SitemapImagesModuleType Module { get; set; }
    public List<ImagesSitemapData> Pages { get; set; }
    public int? Page { get; set; }
    public int? TotalPageCount { get; set; }
}

public class ImagesSitemapData
{
    public string Slug { get; set; }
    public List<string> ImageUrls { get; set; }
}