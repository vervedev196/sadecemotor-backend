## Payment

1. **Payment.API** projesi ödeme işlemlerinin yapıldığı api hizmeti sunan projedir.
2. **Payment.API.Grpc** projesi diğer servislerin kendi aralarında güncel ödeme işlemlerini yapabilmeleri için gRPC servisi sunan projedir.
3. **Payment.Data.Relational** projesinde ödeme ilişkisel olarak kullanılan *Entity* ve *Repository* yer alır. İlişkisel veritabanı olarak *PostgreSQL* kullanılmıştır.

# Tablo yapısı
- **AuditLogs** entity sınıfı, audit_logs tablosuna karşılık gelir. Bu tablo, ödeme işlem loglarını tutar.
- **Cart** entity sınıfı, carts tablosuna karşılık gelir. Bu tablo, sepet bilgilerini tutar.
- **CartItem** entity sınıfı, cart_items tablosuna karşılık gelir. Bu tablo, sepet ürünlerini tutar.
- **Payment** entity sınıfı, payments tablosuna karşılık gelir. Bu tablo, ödeme bilgilerini tutar.
- **PaymentConfig** entity sınıfı, payment_configs tablosuna karşılık gelir. Bu tablo, ödeme konfigürasyonlarını tutar.