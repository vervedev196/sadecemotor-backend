namespace ClassifiedAds.Data.Relational.Enums;

public enum ClassifiedAdStatusType
{
    Draft, // taslak ilan - ilan ekleme aklışı hariç hiç bir yerde görünmez
    PendingReview, // onay bekleme - ilan cms panel üzerinden onaylanlayı bekler | profil - cms
    Active, // onaylı ilan - yayında olan ilan | profil - cms - ilan listeleri
    Passive, // yayından kaldırılmış ilan - yayın süresi içinde yayından kaldırılmış ilan | profil - cms
    Rejected, // reddedilmiş ilan - yeniden düzenlenip review akışına girer| profil - cms
    Ended, // süresi dolmuş ilan | profil - cms
    Deleted, // silinmiş ilan | hiç bir yerde görünmez
    DeletedDraft, // taslak iken iptal olan ilan - hiç bir yerde görünmez
}

public enum ClassifiedAdChangeStatusType
{
    Draft,
    WaitingForReview,
    Accepted,
    Rejected
}