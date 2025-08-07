## Identity

1. **Identity.API** projesi kimlik doğrulama işlemlerinin yapıldığı api hizmeti sunan projedir.
2. **Identity.API.Grpc** projesi diğer servislerin kendi aralarında güncel kullanıcı işlemlerini yapabilmeleri için gRPC servisi sunan projedir.
2. **Identity.Consumer** api tarafından işlenen verilerin elasticsearch ve postgres arasındaki senkronizasyonunun sağlanması için oluşturulan [Masstransit](https://masstransit.io/) implementasyonlarını
   barındırır. [RabbitMQ](https://www.rabbitmq.com/) entegrasyonu sağlanmıştır. Ayrıca loglama işlemlerinin yapılması rollerini de üstlenir.
3. **Identity.Data.ElasticSearch** projesinde kullanıcı ve üyelik bilgilerini kapsayan işlemleri yapması amacıyla elasticsearch implementasyonları yer alır.
4. **Identity.Data.Relational** projesinde üyelik bilgilerine ait ilişkisel olarak kullanılan *Entity* ve *Repository* yer alır. İlişkisel veritabanı olarak *PostgreSQL* kullanılmıştır.

# Entity yapısı ve Tablo ilişkisi

**Önemli Not:** *Aşağıdaki bilgiler hem **elasticsearch** hem de **postgres** tarafında kullanılan entityler için geçerlidir.*

- **Account** entity sınıfı, accounts tablosuna karşılık gelir. Bu tablo, kullanıcıların üyelik bilgilerini tutar.
- **AccountCommunicationPermission** entity sınıfı, account_communication_permissions tablosuna karşılık gelir. Bu tablo, kullanıcıların iletişim izinlerini tutar.
- **AccountEids** entity sınıfı, account_eids tablosuna karşılık gelir. Bu tablo, kullanıcıların E-Devlet bilgilerini tutar.
- **AccountLog** entity sınıfı, account_logs tablosuna karşılık gelir. Bu tablo, kullanıcıların cihaz bilgilerini tutar.
- **AccountNotificationPermission** entity sınıfı, account_notification_permissions tablosuna karşılık gelir. Bu tablo, kullanıcıların bildirim izinlerini tutar.
- **AccountPackage** entity sınıfı, account_packages tablosuna karşılık gelir. Bu tablo, kullanıcıların paket bilgilerini tutar.
- **AccountPackageFeature** entity sınıfı, account_package_features tablosuna karşılık gelir. Bu tablo, kullanıcıların paket özelliklerini tutar.
- **AccountPackageFeatureUsage** entity sınıfı, account_package_feature_usages tablosuna karşılık gelir. Bu tablo, kullanıcıların paket özellik kullanımlarını tutar.
- **AppVersion** entity sınıfı, app_versions tablosuna karşılık gelir. Bu tablo, uygulama versiyonlarını tutar.
- **BusinessAccount** entity sınıfı, business_accounts tablosuna karşılık gelir. Bu tablo, işletme hesaplarını tutar.
- **Claim** entity sınıfı, claims tablosuna karşılık gelir. Bu tablo, kullanıcıların ek özelliklerine ait bilgileri tutar.
- **NotAllowedUserName** entity sınıfı, not_allowed_user_names tablosuna karşılık gelir. Bu tablo, kullanıcıların kullanamayacağı kullanıcı adlarını tutar.
- **NotificationCategory** entity sınıfı, notification_categories tablosuna karşılık gelir. Bu tablo, bildirim kategorilerini tutar.
- **NotificationPermission** entity sınıfı, notification_permissions tablosuna karşılık gelir. Bu tablo, bildirim izinlerini tutar.
- **Package** entity sınıfı, packages tablosuna karşılık gelir. Bu tablo, paket tanımlarını tutar.
- **PackageFeature** entity sınıfı, package_features tablosuna karşılık gelir. Bu tablo, paket özelliklerini tutar.
- **Role** entity sınıfı, roles tablosuna karşılık gelir. Bu tablo, rolleri tutar.