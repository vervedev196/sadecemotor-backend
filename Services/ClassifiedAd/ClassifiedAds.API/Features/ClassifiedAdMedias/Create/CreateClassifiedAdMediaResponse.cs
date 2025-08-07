using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.Create;

public class CreateClassifiedAdMediaResponse
{
    public Guid Id { get; set; }
    public bool IsCover { get; set; }
    public int Order { get; set; }
    public string Url { get; set; }
    public string OriginalUrl { get; set; }
    public ClassifiedAdMediaType MediaType { get; set; }
}