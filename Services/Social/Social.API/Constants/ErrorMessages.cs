namespace Social.API.Constants;

public static class ErrorMessages
{
    public const string CommunityNotFound = "Topluluk bulunamadı";
    public const string CommunityUnauthorized = "Bu işlemi yapmaya yetkiniz yok";
    public const string CommunityAlreadyExists = "Topluluk zaten mevcut";
    public const string FeedNotFound = "Akış bulunamadı";
    public const string PostNotFound = "Gönderi bulunamadı";
    public const string PostLike = "Kendi gönderiniz için beğeni yapamazsınız";
    public const string CommentNotFound = "Yorum bulunamadı";
    public const string Forbidden = "Bu işlemi yapmaya yetkiniz yok";
    public const string AccountListingsNotFound = "Hesaba ait ilanlar bulunamadı";
    public const string AccountCommunityNotFound = "Topluluğa ait hesaplar bulunamadı";
    public const string AccountNotFound = "Hesap bulunamadı";
    public const string EventNotFound = "Etkinlik bulunamadı";
    public const string EventImageNotFound = "Etkinlik resmi bulunamadı";
    public const string EventCanNotBeClosed = "Etkinlik artık kapatılamaz";
    public const string EventUnauthorized = "Bu işlemi yapmaya yetkiniz yok";
    public const string DuplicateEventComplaint = "Bu etkinlik için aynı şikayeti daha önce oluşturdunuz!";
    public const string EventPostNotFound = "Etkinlik gönderisi bulunamadı";
    public const string OwnerAccountCannotRejectHimself = "Sahip olduğunuz hesabı reddedemezsiniz";
    public const string OwnerAccountCannotRemoveHimself = "Sahip olduğunuz hesabı silemezsiniz";
    public const string AlbumAlreadyExists = "Albüm zaten mevcut";
    public const string AlbumNotFound = "Albüm bulunamadı";
    public const string DefaultAlbumCannotBeDeleted = "Varsayılan albüm silinemez";
    public const string AlbumImageNotFound = "Albüm resmi bulunamadı";
    public const string PostCannotBeShared = "Bu gönderi paylaşılamaz";
    public const string FriendshipNotFound = "Arkadaşlık bulunamadı";
    public const string FriendshipAlreadyExists = "Arkadaşlık isteğiniz zaten gönderilmiş";
    public const string PendingFriendshipNotFound = "Bekleyen arkadaşlık bulunamadı";
    public const string CannotAddYourselfAsFriend = "Kendinizi arkadaş olarak ekleyemezsiniz";
    public const string EventExpired = "Etkinlik süresi dolmuş";
    public const string EventStartDateNotValid = "Başlangıç tarihi geçmiş bir tarih olamaz";
    public const string EventEndDateNotValid = "Bitiş tarihi geçmiş bir tarih olamaz";
}