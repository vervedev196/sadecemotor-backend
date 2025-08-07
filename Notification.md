## Notification

1. **Notifications.API** projesi bildirim işlemlerinin yapıldığı api hizmeti sunan projedir.
2. **Notifications.Consumer** diğer servisler tarafından oluşan bildirimlerin  [Masstransit](https://masstransit.io/) implementasyonlarını
   barındırır. [RabbitMQ](https://www.rabbitmq.com/) entegrasyonu sağlanmıştır.
3. **Notifications.Data.Relational** projesinde ilanların ilişkisel olarak kullanılan *Entity* ve *Repository* yer alır. İlişkisel veritabanı olarak *PostgreSQL* kullanılmıştır.

# Tablo yapısı
- **Account** entity sınıfı, accounts tablosuna karşılık gelir. Bu tablo, kullanıcı özet bilgisini tutar.
- **AccountNotification** entity sınıfı, account_notifications tablosuna karşılık gelir. Bu tablo, kullanıcı bildirimlerini tutar.
- **AccountNotificationPermission** entity sınıfı, account_notification_permissions tablosuna karşılık gelir. Bu tablo, kullanıcı bildirim izinlerini tutar.
- **ClassifiedAdNotificationSetting** entity sınıfı, classified_ad_notification_settings tablosuna karşılık gelir. Bu tablo, ilan özel bildirim ayarlarını tutar.
- **CommunityNotificationSetting** entity sınıfı, community_notification_settings tablosuna karşılık gelir. Bu tablo, topluluk özel bildirim ayarlarını tutar.
- **FavoriteListClassifiedAd** entity sınıfı, favorite_list_classified_ads tablosuna karşılık gelir. Bu tablo, kullanıcıların favori ilan listelerini tutar.(deprecated)
- **FavoriteListNotificationSetting** entity sınıfı, favorite_list_notification_settings tablosuna karşılık gelir. Bu tablo, kullanıcıların favori ilan listeleri için bildirim ayarlarını tutar.
- **Notification** entity sınıfı, notifications tablosuna karşılık gelir. Bu tablo, bildirimleri tutar.
- **NotificationCategory** entity sınıfı, notification_categories tablosuna karşılık gelir. Bu tablo, bildirim kategorilerini tutar.
