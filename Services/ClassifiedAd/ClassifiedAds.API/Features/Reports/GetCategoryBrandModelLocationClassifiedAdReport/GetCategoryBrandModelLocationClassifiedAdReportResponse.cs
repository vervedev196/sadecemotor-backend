using Newtonsoft.Json;

namespace ClassifiedAds.API.Features.Reports.GetCategoryBrandModelLocationClassifiedAdReport;

[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
public class GetCategoryBrandModelLocationClassifiedAdReportResponse
{
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public Guid? BrandId { get; set; }
    public string? BrandName { get; set; }
    public Guid? ModelId { get; set; }
    public string? ModelName { get; set; }
    public Guid? CityId { get; set; }
    public string? CityName { get; set; }
    public int? Count { get; set; }
}