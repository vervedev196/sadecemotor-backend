namespace SadeceMotor.Shared.Constants;

public static class DeeplinkRoutes
{
    public static string ClassifiedAdDetail(string classifiedAdSlug, int classifiedAdNumber) => $"/ilan/{classifiedAdSlug}-{classifiedAdNumber}";
    public const string ProfileClassifiedAds = "/profil/ilanlarim";
    public const string ProfileMessages = "/profil/mesajlar";
    public static string ProfileMessageDetail(string conversationId) => $"/profil/mesajlar/{conversationId}";
    public static string CommunityDetail(Guid communityId)  => $"/sadecebiz/topluluklar/{communityId}/feed";
    public static string PostDetail(Guid postId)  => $"/sadecebiz/post/{postId}";
    public static string EventDetail(Guid eventId)  => $"/sadecebiz/etkinlikler/{eventId}";
    public const string SocialMessages = "/sadecebiz/profil/mesajlarim";
    public static string SocialMessageAccountDetail(Guid accountId) => $"/sadecebiz/profil/mesajlarim/{accountId}";
    public const string SocialProfile = "/sadecebiz/profil";
    public static string SocialAccountProfile(string accountId) => $"/sadecebiz/profil/{accountId}";
}