namespace Identity.API.Constants;

public static class ErrorMessages
{
    public const string TokenExpired = "OTP süresi geçmiş.";
    public const string AccountNotFound = "Hesap bulunamadı";
    public const string AccountAlreadyExist = "Hesap zaten mevcut";
    public const string AccountActivationCodeNotValid = "Hesap aktivasyon kodu geçersiz";
    public const string AccountAlreadyActivated = "Hesap zaten aktif";
    public const string AccountForbidden = "Bu işlemi yapmaya yetkiniz yok";
    public const string AccountLoginCodeNotValid = "Hesap giriş kodu geçersiz";
    public const string AccountUsernameAlreadyExist = "Kullanıcı adı başka bir kullanıcı tarafından kullanılıyor.";
    public const string ConfirmedAccountCannotUpdate = "Hesap zaten aktif";
    public const string UpdateAfterConfirmationNotAllowed = "Onaylanmış hesap güncellenemez.";
    public const string AccountAlreadyValidated = "numarası başka bir hesapla bağlantılı olduğu için doğrulama başarısız oldu.";


    
    public const string LoginProviderNotAcceptable = "Sağlayıcı olarak sadece Google ve Apple deteklenmektedir.";
    public const string ExternalLoginFailed = "Giriş işlemi başarısız.";
    public const string ExternalLoginFailedEmailAddressIsNull = "Giriş işlemi başarısız. E-Posta hesabı değeri boş olamaz.";
    public const string ExternalLoginFailedBusinessAccount = "Kurumsal hesaplar için bu giriş türü uygun değil.";
    
    public const string RoleNotFound = "Rol bulunamadı";
    public const string RoleExist = "Rol mevcut";
    public const string RoleNotCreated = "Rol oluşturulamadı";

    
    public const string ProfileImageCannotBeNull = "Profil resmi boş olamaz";
    public const string PhoneNumberAlreadyConfirmed = "Telefon numarası zaten onaylanmış";

    public const string PackageNotFound = "Paket bilgisi bulunamadı.";
    public const string AccountPackageNotFound = "Kullanıcıya tanımlı paket bilgisi bulunamadı.";
    public const string ActivatedAccountPackageCanNotDelete = "Kullanıcıya tanımlı aktif paket silinemez.";
    public const string PackagePeriodNotDefined = "Paket period bilgisi bulunamadı.";
    public const string BusinessAccountAlreadyExist = "Kurumsal hesap daha önce oluşturulmuş.";
    public const string BusinessAccountNotFound = "Kurumsal hesap bulunamadı.";
    public const string LocationtNotFound = "Konum bulunamadı.";
    public const string CityNotFound = "Şehir bulunamadı.";
    public const string TownNotFound = "İlçe bulunamadı.";
    public const string EmailAlreadyExists = "E-posta adresi uygun değil.";
    public const string EmailBelongsToDeletedAccount = "E-posta adresi uygun değil.";
    public const string BusinessAccountNotActivated = "Kurumsal hesap aktif değil. Lütfen websitesi üzerinden aktivasyon adımlarını takip edin.";
    public const string PhoneNumberMustBeValid = "Doğrulanmış bir telefon numarası bulunamadı.";
    public const string PhoneNumberCannotBeEmpty = "Telefon numarası boş olamaz!";
    public const string TaxNumberMustBeValid = "Doğrulanmış bir vergi numarası bulunamadı.";
    public const string BannedUserName = "Bu kullanıcı adı kullanılmaktadır. Lütfen farklı bir kullanıcı adı giriniz.";

    public const string ClaimAlreadyExist = "İzin türü zaten mevcut.";
    public const string ClaimNotFound = "İzin türü bulunamadı.";
    public const string AppVersionNotFound = "Uygulama versiyonu bulunamadı.";
    public const string ImageFormatError = "Resim formatı beklenen formatta değil";

    public const string AytemizAccountAlreadyRegistered = "Aytemiz hesabı daha önce oluşturulmuş.";
}