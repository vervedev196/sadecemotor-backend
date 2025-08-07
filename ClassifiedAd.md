## ClassifiedAd

1. **ClassifiedAds.API** projesi ilan işlemlerinin yapıldığı api hizmeti sunan projedir.
2. **ClassifiedAds.API.Grpc** projesi diğer servislerin kendi aralarında güncel ilan işlemlerini yapabilmeleri için gRPC servisi sunan projedir.
3. **ClassifiedAds.BackgroundJobs** projesinde ilanlar ile ilgili belirli aralıklarda çalışan cronlar yer alır. Cronlar [Hangfire](https://www.hangfire.io/) ile çalışmaktadır.
3. **ClassifiedAds.Consumer** api tarafından işlenen verilerin elasticsearch ve postgres arasındaki senkronizasyonunun sağlanması için oluşturulan [Masstransit](https://masstransit.io/) implementasyonlarını
   barındırır. [RabbitMQ](https://www.rabbitmq.com/) entegrasyonu sağlanmıştır.
3. **ClassifiedAds.Data.ElasticSearch** projesinde ilan api tarafında yürütülen ekleme, güncelleme, silme ve filtreleme işlemlerinin hızlı bir şekilde yapması amacıyla elasticsearch implementasyonları yer alır.
4. **ClassifiedAds.Data.Relational** projesinde ilanların ilişkisel olarak kullanılan *Entity* ve *Repository* yer alır. İlişkisel veritabanı olarak *PostgreSQL* kullanılmıştır.

# Tablo yapısı
- **AcceleratePackage** entity sınıfı, accelerate_packages tablosuna karşılık gelir. Bu tablo, gazla paketlerini tutar.
- **AcceleratePackagePrice** entity sınıfı, accelerate_package_prices tablosuna karşılık gelir. Bu tablo, gazla paketlerinin kategori bazlı fiyatlarını tutar.
- **Brand** entity sınıfı, brands tablosuna karşılık gelir. Bu tablo, marka bilgilerini tutar.
- **BrandModel** entity sınıfı, brand_models tablosuna karşılık gelir. Bu tablo, markalara bağlı model bilgilerini tutar.
- **BrandPool** entity sınıfı, brand_pools tablosuna karşılık gelir. Bu tablo, ilan eklerken oluşturulan geçici markaları tutar.
- **Category** entity sınıfı, categories tablosuna karşılık gelir. Bu tablo, kategori bilgilerini tutar.
- **City** entity sınıfı, cities tablosuna karşılık gelir. Bu tablo, şehir bilgilerini tutar.
- **ClassifiedAd** entity sınıfı, classified_ads tablosuna karşılık gelir. Bu tablo, ilan bilgilerini tutar.
- **ClassifiedAdAcceleratePackage** entity sınıfı, classified_ad_accelerate_packages tablosuna karşılık gelir. Bu tablo, ilanların gazla paketlerini tutar.
- **ClassifiedAdComplaint** entity sınıfı, classified_ad_complaints tablosuna karşılık gelir. Bu tablo, ilan şikayetlerini tutar.
- **ClassifiedAdEdit** entity sınıfı, classified_ad_edits tablosuna karşılık gelir. Bu tablo, ilan düzenlemelerini tutar.
- **ClassifiedAdEditMedia** entity sınıfı, classified_ad_edit_medias tablosuna karşılık gelir. Bu tablo, ilan düzenlemelerine ait medyaları tutar.
- **ClassifiedAdFilter** entity sınıfı, classified_ad_filters tablosuna karşılık gelir. Bu tablo, özel ilan filtrelerini tutar. Örnek Anasayfada bulunan çok arananlar.
- **ClassifiedAdMedia** entity sınıfı, classified_ad_medias tablosuna karşılık gelir. Bu tablo, ilan medyalarını tutar.
- **Conversation** entity sınıfı, conversations tablosuna karşılık gelir. Bu tablo, ilanlar ile ilgili konuşmaları tutar.
- **ConversationComplains** entity sınıfı, conversation_complains tablosuna karşılık gelir. Bu tablo, konuşma şikayetlerini tutar.
- **DataImport** entity sınıfı, data_imports tablosuna karşılık gelir. Bu tablo, motorsiklet ile ilgili veri import işlemlerini tutar.
- **FavoriteClassifiedAd** entity sınıfı, favorite_classified_ads tablosuna karşılık gelir. Bu tablo, kullanıcıların favori liste ilanlarını tutar.
- **FavoriteClassifiedAdList** entity sınıfı, favorite_classified_ad_lists tablosuna karşılık gelir. Bu tablo, kullanıcıların favori ilan listelerini tutar.
- **Menu** entity sınıfı, menus tablosuna karşılık gelir. Bu tablo, anasayfa menü verilerini tutar.
- **MenuItem** entity sınıfı, menu_items tablosuna karşılık gelir. Bu tablo, anasayfa menü item verilerini tutar.
- **Message** entity sınıfı, messages tablosuna karşılık gelir. Bu tablo, konuşma mesajlarını tutar.
- **Metadata** entity sınıfı, metadata tablosuna karşılık gelir. Bu tablo, ilana ait metadata bilgilerini tutar.
- **MetadataForm** entity sınıfı, metadata_forms tablosuna karşılık gelir. Bu tablo, kategoriye ait metadata form (ilan oluşturulurken ekrana çıkan 'Detay' ve 'Ek Detay') bilgilerini tutar.
- **MetadataType** entity sınıfı, metadata_types tablosuna karşılık gelir. Bu tablo, metadata tiplerini tutar.
- **MetadataTypeConfig** entity sınıfı, metadata_type_configs tablosuna karşılık gelir. Bu tablo, metadata tiplerine ait konfigürasyonları tutar.
- **MetadataTypeGroup** entity sınıfı, metadata_type_groups tablosuna karşılık gelir. Bu tablo, motorsiklet metadata tiplerine ait grupları tutar (Karşılatırmadaki gruplar).
- **MetadataValue** entity sınıfı, metadata_values tablosuna karşılık gelir. Bu tablo, metadata tipe ait değerler tutar.
- **MotorcycleComparison** entity sınıfı, motorcycle_comparisons tablosuna karşılık gelir. Bu tablo, motorsiklet karşılaştırmalarını tutar.
- **MotorcycleComparisonRating** entity sınıfı, motorcycle_comparison_ratings tablosuna karşılık gelir. Bu tablo, motorsiklet karşılaştırmalarına ait ratingleri tutar.
- **MotorcycleEditorReview** entity sınıfı, motorcycle_editor_reviews tablosuna karşılık gelir. Bu tablo, motorsiklet editör incelemelerini tutar.
- **MotorcycleMetadataTypeValue** entity sınıfı, motorcycle_metadata_type_values tablosuna karşılık gelir. Bu tablo, motorsiklet metadata tiplerine ait değerleri tutar (Karşılaştırma ekranı verileri).
- **Town** entity sınıfı, towns tablosuna karşılık gelir. Bu tablo, ilçe bilgilerini tutar.
- **VehicleType** entity sınıfı, vehicle_types tablosuna karşılık gelir. Bu tablo, motorsiklet tiplerini tutar.