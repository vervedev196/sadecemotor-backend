using SadeceMotor.Shared.Constants;

namespace ClassifiedAds.API.Extensions;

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
        return $"{ApiConfigurationConstants.WebUrl}/karsilastirma/detay/{string.Join("-vs-", motorcycleIds)}";
    }
}