## Social

1. **Social.API** projesi sosyal medya işlemlerinin yapıldığı api hizmeti sunan projedir.
2. **Social.Consumer** api tarafından işlenen verilerin elasticsearch ve postgres arasındaki senkronizasyonunun sağlanması için oluşturulan [Masstransit](https://masstransit.io/) implementasyonlarını
   barındırır. [RabbitMQ](https://www.rabbitmq.com/) entegrasyonu sağlanmıştır.
3. **Social.Data.ElasticSearch** projesinde sosyal medya api tarafında yürütülen ekleme, güncelleme, silme ve filtreleme işlemlerinin hızlı bir şekilde yapması amacıyla elasticsearch implementasyonları yer alır.
4. **Social.Data.Relational** projesinde sosyal medyaya ait ilişkisel kullanılan *Entity* ve *Repository* yer alır. İlişkisel veritabanı olarak *PostgreSQL* kullanılmıştır.

# Entity yapısı ve Tablo ilişkisi

**Önemli Not:** *Aşağıdaki bilgiler hem **elasticsearch** hem de **postgres** tarafında kullanılan entityler için geçerlidir.*

- **AccountCommunity** entity sınıfı, account_communities tablosuna karşılık gelir. Bu tablo, kullanıcıların topluluklara üyeliklerini tutar.
- **AccountEvent** entity sınıfı, account_events tablosuna karşılık gelir. Bu tablo, kullanıcıların etkinliklere katılımlarını tutar.
- **Album** entity sınıfı, albums tablosuna karşılık gelir. Bu tablo, kullanıcıların motorlarına yükledikleri fotoğrafları tutar.
- **AlbumImage** entity sınıfı, album_images tablosuna karşılık gelir. Bu tablo, kullanıcıların albümlerine ait fotoğrafları tutar.
- **ClassifiedAdPost** entity sınıfı, classified_ad_posts tablosuna karşılık gelir. Bu tablo, kullanıcıların feed akışında paylaştıkları ilanları tutar.
- **Comment** entity sınıfı, comments tablosuna karşılık gelir. Bu tablo, kullanıcıların paylaşımlarına yaptıkları yorumları tutar.
- **CommentLike** entity sınıfı, comment_likes tablosuna karşılık gelir. Bu tablo, kullanıcıların yorumlarına yaptıkları beğenileri tutar.
- **Community** entity sınıfı, communities tablosuna karşılık gelir. Bu tablo, kullanıcıların oluşturduğu toplulukları tutar.
- **CommunityComplain** entity sınıfı, community_complains tablosuna karşılık gelir. Bu tablo, kullanıcıların topluluklara yaptıkları şikayetleri tutar.
- **Conversation** entity sınıfı, conversations tablosuna karşılık gelir. Bu tablo, kullanıcıların birbirleriyle yaptıkları gerçek zamanlı konuşmaları tutar.
- **ConversationComplain** entity sınıfı, conversation_complains tablosuna karşılık gelir. Bu tablo, kullanıcıların birbirleriyle yaptıkları konuşmalara yaptıkları şikayetleri tutar.
- **ConversationMessage** entity sınıfı, conversation_messages tablosuna karşılık gelir. Bu tablo, kullanıcıların birbirleriyle yaptıkları konuşmalarda gönderdikleri mesajları tutar.
- **Event** entity sınıfı, events tablosuna karşılık gelir. Bu tablo, kullanıcıların oluşturduğu etkinlikleri tutar.
- **EventComplain** entity sınıfı, event_complains tablosuna karşılık gelir. Bu tablo, kullanıcıların etkinliklere yaptıkları şikayetleri tutar.
- **EventPost** entity sınıfı, event_posts tablosuna karşılık gelir. Bu tablo, kullanıcıların etkinliklerle ilgili paylaşımlarını tutar.
- **Friendship** entity sınıfı, friendships tablosuna karşılık gelir. Bu tablo, kullanıcıların birbirleriyle olan arkadaşlık ilişkilerini tutar.
- **Post** entity sınıfı, posts tablosuna karşılık gelir. Bu tablo, kullanıcıların paylaşımlarını tutar.
- **PostCommunity** entity sınıfı, post_communities tablosuna karşılık gelir. Bu tablo, kullanıcıların topluluklara yaptıkları paylaşımları tutar.
- **PostComplain** entity sınıfı, post_complains tablosuna karşılık gelir. Bu tablo, kullanıcıların paylaşımlarına yaptıkları şikayetleri tutar.
- **PostLike** entity sınıfı, post_likes tablosuna karşılık gelir. Bu tablo, kullanıcıların paylaşımlarına yaptıkları beğenileri tutar.
- **PostMedia** entity sınıfı, post_medias tablosuna karşılık gelir. Bu tablo, kullanıcıların paylaşımlarına yükledikleri medyaları tutar.
- **RoutePost** entity sınıfı, route_posts tablosuna karşılık gelir. Rota için oluşturulmuştu fakat bu fazda kullanıma açılmadı.