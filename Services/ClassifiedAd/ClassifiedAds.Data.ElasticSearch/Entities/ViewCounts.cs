using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class ViewCounts
{
    [Number(NumberType.Integer, Name = "detail_view_count")]
    public int DetailViewCount { get; set; }
    [Number(NumberType.Integer, Name = "category_view_count")]
    public int CategoryViewCount { get; set; }
    [Number(NumberType.Integer, Name = "brand_view_count")]
    public int BrandViewCount { get; set; }
    [Number(NumberType.Integer, Name = "showcase_view_count")]
    public int ShowcaseViewCount { get; set; }
    [Number(NumberType.Integer, Name = "explore_view_count")]
    public int ExploreViewCount { get; set; }
}