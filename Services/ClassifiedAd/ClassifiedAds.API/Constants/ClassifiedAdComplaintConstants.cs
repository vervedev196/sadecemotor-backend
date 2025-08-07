namespace ClassifiedAds.API.Constants;

public class ClassifiedAdComplaintConstants
{
    public static Dictionary<int, string> ComplaintReasons { get; } = new()
    {
        { 1, "İlanda belirtilen ürün/hizmet satılmış" },
        { 2, "İlan kategorisi hatalı" },
        { 3, "İlan bilgileri hatalı veya yanlış" },
        { 4, "İlan birden fazla kere yayımlanmış" },
        { 5, "İlan sahibine ulaşamıyorum" },
        { 6, "Uygunsuz" },
        { 7, "Diğer" }
    };
}