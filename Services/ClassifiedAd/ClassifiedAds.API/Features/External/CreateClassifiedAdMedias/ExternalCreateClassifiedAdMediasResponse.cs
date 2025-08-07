using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.External.CreateClassifiedAdMedias
{
    public class ExternalCreateClassifiedAdMediasResponse
    {
        public Guid Id { get; set; }
        public bool IsCover { get; set; }
        public int Order { get; set; }
        public string Url { get; set; }
        public bool WatermarkApplied { get; set; }
        public ClassifiedAdMediaType MediaType { get; set; }
    }
}