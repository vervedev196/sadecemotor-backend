using SadeceMotor.Shared.Constants;

namespace ClassifiedAds.API.Grpc.Extensions;

public static class ShareUrlExtensions
{
    public static string GetClassifiedAdDetailShareUrl(string slug, int classifiedAdNumber)
    {
        if (classifiedAdNumber <= 0 && string.IsNullOrEmpty(slug)) return string.Empty;

        return $"{ApiConfigurationConstants.WebUrl}/ilan/{slug}-{classifiedAdNumber}";
    }
    
    public static string GetMotorcycleCompareShareUrl(List<Guid> motorcycleIds)
    {
        if (motorcycleIds.Contains(Guid.Empty)) return string.Empty;
        List<string> prepareParameters = motorcycleIds.Select(s => $"motorcycleIds={s}").ToList();
        return $"{ApiConfigurationConstants.WebUrl}/karsilastirma?{string.Join("&", prepareParameters)}";
    }
}