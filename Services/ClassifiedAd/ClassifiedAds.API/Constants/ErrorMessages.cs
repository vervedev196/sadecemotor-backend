namespace ClassifiedAds.API.Constants;

public static class ErrorMessages
{
    public const string BrandPoolNotFound = "Yeni marka bulunamadı";
    public const string BrandNotFound = "Marka bulunamadı";
    public const string BrandAlreadyExist = "Marka zaten mevcut";
    public const string BrandHasModelDeleteException = "Marka silinemez. Markaya ait model bulunmaktadır.";

    public const string BrandModelNotFound = "Model bulunamadı";
    public const string BrandModelAlreadyExist = "Model zaten mevcut";
    public const string BrandModelRelatedToClassifiedAdd = "Model ilanla ilişkilidir. Silinemez.";

    public const string CategoryAlreadyExist = "Kategori zaten mevcut";

    public const string ClassifiedAdComplaintReasonTypeNotFound = "Şikayet türü hatalı";

    public const string PaymentRequiredForActivatingClassifiedAd = "İlan yayına alınabilmesi için ödeme yapılmalı.";
    public const string ClassifiedAdNotFound = "İlan bulunamadı";
    public const string DuplicateClassifiedAdComplaint = "Aynı ilan için aynı şikayeti daha önce oluşturdunuz!";
    public const string CityNotFound = "Şehir bulunamadı";
    public const string CategoryNotFound = "Kategori bulunamadı";
    public const string ChildCategoriesNotFound = "Alt kategoriler bulunamadı";
    public const string TownNotFound = "İlçe bulunamadı";

    public const string MetadataTypeNotFound = "Metadata type bulunamadı";
    public const string MetadataTypeAlreadyExists = "Metadata type zaten mevcut";
    public const string CategoryRelatedToMetadataType = "Katagori MetadataType ile ilişkilendirilmiş. Silinemez.";

    public const string MetadataTypeGroupAlreadyExists = "Metadata type group zaten mevcut";
    public static string MetadataTypeGroupNotFound = "Type Group değeri bulunamadı";
    public static string MetadataTypeGroupIsUsingNotBeDeleted = "Type Group değeri kullanımda olduğu için silinemez";

    public const string MotorcycleMetadataTypeValuesAlreadyExists = "Motorcycle metadata type değeri zaten mevcut";
    public const string MotorcycleMetadataTypeValuesNotFound = "Değer bulunamadı";

    public const string MetadataFormAlreadyExists = "Metadata form zaten mevcut";
    public const string MetadataFormNotFound = "Metadata form bulunamadı";
    public const string MetadataFormLabelDuplicate = "Aynı isimde birden fazla Metadata Form eklenemez";
    public const string CategoryRelatedToMetadataForm = "Katagori MetadataForm ile ilişkilendirilmiş. Silinemez.";

    public const string MetadataValueAlreadyExists = "Metadata value zaten mevcut";

    public const string ClassifiedAdMediaCoverAlreadyExists = "Kapak görseli mevcut.";
    public const string ClassifiedAdMediaEngineVideoAlreadyExists = "İlana sadece 1 tane motor sesi videosu ekleyebilirsiinz.";
    public const string ClassifiedAdMediaVideoAlreadyExists = "İlana sadece 2 tane video ekleyebilirsiniz.";
    public const string CategoryRelatedToClassifiedAd = "Katagori ClassifiedAd ile ilişkilendirilmiş. Silinemez.";

    public const string MotorcycleComparisonNotFound = "Karşılaştırma bulunamadı.";
    public const string MotorcycleComparisonRatingAlreadyExists = "Sadece bir defa oy verilebilir.";
    public const string MotorcycleNotFound = "Motorsiklet bulunamadı";
    public const string MotorcycleAlreadyExist = "Motorsiklet zaten mevcut";
    public const string InvalidBrandAndBrandModelInformation = "Marka ve Model bilgisi geçersiz!";


    public const string NotAllowedMediaType = "Bu medya tipi eklenemez";
    public const string MetadataValueNotFound = "Metadata değeri bulunamadı";
    public const string MetadataValueIsUsingNotBeDeleted = "Metadata değeri kullanımda olduğu için silinemez";
    public const string CategoryCanNotDeleted = "Kategori silinemez.";
    public const string ClassifiedAdCoverImageNotFound = "İlan kapak görseli olmadan yayına alınamaz.";

    public const string MetadataFormControlTypeMustBeDropdown =
        "Seçilebilir değeri olan meta tipleri dropdown olmalı.";

    public const string VehicleTypeAlreadyExist = "Motorsiklet tipi zaten mevcut";
    public const string FilterSlugDataResponseNotValid = "Filtre slug data response geçerli değil";
    public const string ClassifiedAdStatusNotAcceptable = "İlan statüsü bu aşamada desteklenmiyor.";
    public const string Forbidden = "Bu işlemi yapmaya yetkiniz yok";

    public static string DynamicFormValuesAreRequired(string label) => $"{label} alanları gerekli";
    public static string DynamicFormValuesAreWrong(string label) => $"'{label}' alanları hatalı";

    public const string ClassifiedAdMediaNotFound = "İlan medyası bulunamadı";
    public const string AcceleratePriceNotFound = "Gazla fiyatı bulunamadı";
    public const string ClassifiedAdAcceleratePackageNotFound = "İlana ait gazla paketi bulunamadı";

    public const string ProductTypeNotFound = "Motor tipi bulunamadı";

    public const string FavoriteListAlreadyExist = "Aynı isimde favori listesi mevcut";
    public const string FavoriteClassifiedAdListNotFound = "Favori listesi bulunamadı";
    public const string FavoriteClassifiedAdAlreadyExist = "Favori ilan daha önce listeye eklenmiş";
    public const string FavoriteClassifiedAdNotFound = "Favori ilan bulunamadı";

    public const string VehicleTypeNotFound = "Araç tipi bulunamadı";

    public const string ClassifiedAdWithEndedStatusCanNotBeActivated = "Süresi dolmuş ilan Active statüsüne geçirilemez";
    public const string OnlyPendingReviewStatusClassifiedAdCanBeRejected = "Sadece Draft statüsündeki ilanlar Rejected statüsüne geçirilebilir";
    public const string OnlyPassiveAndPendingReviewStatusClassifiedAdCanBeActivated = "Sadece PendingReview ve Passive statüsündeki ilanlar Active statüsüne geçirilebilir";
    public const string ClassifiedAdStatusCanBeActiveOrPassive = "İlan statüsü mevcut ile farklı ve Aktif veya Pasif olmalıdır.";

    public const string ConversationNotFound = "Konuşma bulunamadı";
    public const string ConversationComplainAlreadyExists = "Bu konuşma için şikayet daha önce oluşturulmuş";
    public const string CategoryRelatedToBrand = "Katagori marka ile ilişkilendirilmiş. Silinemez.";
    public const string CategoryBrandCategoryMismatch = "Kategori marka ile eşleşmiyor";

    public const string AccountNotFound = "Hesap bulunamadı";

    public const string ClassifiedAdEditNotFound = "İlan düzenlemesi bulunamadı";
    public const string ClassifiedAdEditAlreadyApproved = "İlan düzenlemesi zaten onaylanmış";

    public const string ClassifiedRegularityConfigurationError = "Yasal düzenleme için konfigurasyon hatası var!";
    public const string ClassifiedRegularityError = "Yasal düzenlemelere göre bu km sınırında araç satışı gerçekleştiremezsin!";
    public const string YouCannotSellNewVehicleWithUsedStatus = "Yeni aracın kilometresi sıfırdan büyük olamaz!";
    public const string UsedSparePartsConditionNotAllowed = "Çıkma parça durumu için 'Sıfır' seçilemez!";
    
    public const string DataImportFileNameAlreadyExist = "Aynı isimle dosya zaten mevcut!";
    public const string InvalidFileExtension = "Geçersiz dosya uzantısı!";
    public const string DataImportNotFound = "Dosya bulunamadı!";
    public const string DataImportMediaUploadFailed = "Dosya yüklenirken hata oluştu!";
}