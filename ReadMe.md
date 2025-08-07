# SADECEMOTOR.COM

# Kullanılan Teknolojiler

- dotnet 8 LTS
- PostgreSQL
- Redis
- ElasticSearch ( AWS üzerinde OpenSearch 7.10 )
- RabbitMQ
- Hangfire
- AWS Simple Storage Service
- Identity Server 4
- GRPC
- Insider
- ParamPOS
- EDM Bilişim E-Fatura
- JetSMS
- JETIYS
- Git

# Mimari

Uygulama microservice yapısı kullanılarak tasarlansa da devops talebiyle kubernetes desteği kaldırılıp hibrit yapı kullanılmıştır. Uygulamalar AWS Fargate tarafından yönetilmektedir.

Projeler kendi içerisinde hem postgres, hem de elasticsearch ile çalışmakta ve her servis kendi sorumluluğundaki veritabanları üzerinden okuma ve yazma işlemi yapmaktadır. Postgres işlemleri dotnet
core içerisinde bulunan Entity Framework Core ile yapılmakta, ElasticSearch işlemleri ElasticSearch NEST ile yapılmaktadır.

Kimlik doğrulama servisi olarak Identity Server yapısı kurularak servislerin kimlik doğrulama işlemleri merkezileştirilmiştir.

İlişkisel veritabanı olarak *PostgreSQL* tercih edilmiştir. Arama ve filtreleme işlemleri için arama motoru olarak *ElasticSearch* tercih edilmiştir.

Projede Clean Architecture mimarisi kullanılmıştır.

Solution içerisinde bulunan *Data.Relational* uzantılı postgres işlemlerini yürüten projelerde *migration* işlemleri *Migrations* klasörü altında tutulmaktadır. Projede genel olarak *Code First*
yaklaşımı benimsenmiştir. Entity yapısı ve konfigurasyonları için `Migrations/Configurations` klasörü altında fluent api kullanılarak yapılandırılmıştır. İsimlendirme standardı olarak *snake_case* kullanılmıştır.
Her entity için ayrı bir *Configuration* sınıfı oluşturulmuştur.

`Shared/SadeceMotor.Shared/Contracts` klasörü altında projeler arası iletişimde kullanılan Consumer eventleri bulunmaktadır. Bu eventler RabbitMQ üzerinden servisler arası iletişimi sağlamaktadır.

## Git ve Branch Stratejisi

Projede [GitHub](https://www.github.com/) kullanılıp GitFlow branch stratejisi tercih edilmiştir. Daha fazla detay için [tıklayın](https://nvie.com/posts/a-successful-git-branching-model/)

## Servisler

- [Ortak kullanılan projeler ( Shared )](Shared.md)
- [Kimlik Doğrulama](Identity.md)
- [İlan](ClassifiedAd.md)
- [Sosyal Medya](Social.md)
- [İçerik](Content.md)
- [Bildirim](Notification.md)
- [Ödeme](Payment.md)

## Default Sql Scriptler

- [Default Sql Scriptler](DefaultSqlScripts.md)

## ElasticSearch Senkronizasyon Endpointleri

- Tüm İlanlar için senkronizasyon: `GET {ilan}/feed-data/feed-es`
- Tüm Filtre Sluglar için senkronizasyon: `GET {ilan}/feed-data/filter-slugs`

- Kullanıcıya ait ilanlar için senkronizasyon: `GET {identity}/accounts/feed-es`

- Topluluklar için senkronizasyon: `GET {social}/communities/es/re-index`
- Etkinlikler için senkronizasyon: `GET {social}/events/es/re-index`
- Postlar için senkronizasyon: `GET {social}/posts/es/re-index`