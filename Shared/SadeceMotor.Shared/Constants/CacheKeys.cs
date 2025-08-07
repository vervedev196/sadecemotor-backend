namespace SadeceMotor.Shared.Constants;

public class CacheKeys
{
    public static string ClassifiedAdDetail(int classifiedAdNumber) => $"GetByNumberRequest:{classifiedAdNumber}";
    public static string BlogContent(string contentId) => $"BlogContent:{contentId}";
    public static string SliderContent(string position) => $"BlogContent:{position}";
    public static string Dashboard() => $"Dashboard:Dashboard";
    public static string AytemizPaymentCodeFilters() => $"AytemizPaymentCodeFilters:AytemizPaymentCodeFilters";
}