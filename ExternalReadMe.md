External API Dökümanı

Authorization Token Alma Adımları:


Listing Preprod Swagger Url: https://preprod-sm-listings.sadecemotor.com/swagger/index.html
Listing Production Url: https://sm-listings.sadecemotor.com/swagger/index.html

Identity Preprod Swagger Url: https://preprod-sm-identity.sadecemotor.com/swagger/index.html
Identity Production Url: https://sm-identity.sadecemotor.com/swagger/index.html

Token alma akışı;
İlk olarak OTP kod için aşağıdaki endpoint kullanılır.

URl: https://sm-identity.momentup.com/authentication/request_code

Örnek: `curl -X 'POST' \
'https://sm-identity.momentup.com/authentication/request_code' \
-H 'accept: text/plain' \
-H 'Content-Type: application/json-patch+json' \
-d '{
"email": "ali.kayhan@momentup.com",
}'`

Daha Sonra https://sm-identity.sadecemotor.com/connect/token adresine
x-www-form-url-encoded şeklinde aşağıdaki bilgiler gönderilir.
`client_id:management
client_secret:secret
grant_type:password
username:ali@momentup.com
password:111111
scope:SadeceMotor profile openid offline_access`

Dönen token ile işlem yapabilirisiniz.

İlan verebilmek için gerekli veriler aşağıdaki endpointler aracılığı ile alınabilir.
external/listing POST

* categoryId (*): Kategori listesi:
  https://sm-listings.sadecemotor.com/categories endpoint ile alınabilir.

* brandId (*): Kategoriye ait marka listesi kategori listesinden dönen Guid ID'ler aracılığı ile alınabilir.
  https://sm-listings.sadecemotor.com/brands/{categoryId}

* modelId: Markaya ait model listesi marka listesinden dönen Guid ID'ler aracılığı ile alınabilir.
  https://sm-listings.sadecemotor.com/brand_models/{brandId}

* cityId (*): Şehir listesi:
  https://sm-listings.sadecemotor.com/cities endpoint ile alınabilir.

* townId (*): Şehirlere ait ilçe listesi şehir listesinden dönen Guid ID'ler aracılığı ile alınabilir.
  https://sm-listings.sadecemotor.com/city/{cityId}/towns

* details (*): Kategoriye ait detay listesi kategori listesinden dönen Guid ID'ler aracılığı ile alınabilir. Ek olarak form type gönderilmelidir.
  https://sm-listings.sadecemotor.com/metadata_forms/{categoryId}?formType={formType}

* title (*): İlanın başlığı.
* description (*): İlanın açıklaması.
* amount (*): İlanın fiyatı. Decimal olarak gönderilmelidir.
* communicationPreference (*): İletişim izni. Enum olarak gönderilmelidir.
* accountEmail (*): İlanın oluşturulacağı kullanıcının e-posta adresi.
* status (*): İlanın durumu. Enum olarak gönderilmelidir.
* loggable (*): Bu alan dikkate alınmıyor.



İlanın detayları aşağıdaki endpoint ile alınabilir.
/external/listing/{classifiedAdId}

https://sm-listings.sadecemotor.com/external/listing/{classifiedAdId}

İlan listesi aşağıdaki endpoint ile alınabilir.
/external/listings

Sayfalama mevcuttur ve zorunludur.
parametreler: email, pageIndex ve pageSize
PageSize maksimum 100 olabilir.
https://sm-listings.sadecemotor.com/external/listings?email={email}&pageIndex=1&pageSize=10

Aşağıdaki endpoint aracılığı ile ilan güncellenebilir.
/external/listing/{classifiedAdId}


* title: İlanın başlığı.
* description: İlanın açıklaması.
* amount: İlanın fiyatı. Decimal olarak gönderilmelidir.
* status: İlanın durumu. Enum olarak gönderilmelidir.
* loggable: Bu alan dikkate alınmıyor.



Aşağıdaki endpoint aracılığı ile ilana görseller eklenebilir.
/external/listing-media/{classifiedAdId}

https://sm-listings.sadecemotor.com/external/listing-media/{classifiedAdId}

* isCover: İlanın öne çıkan görseli.
* order: Görselin sırası. 0'dan büyük olmalıdır.
* mediaType: Eklenecek medyanın tipi. Enum olarak gönderilmelidir.
* File: Yüklenecek dosya.
* Loggable.LogRequest, Loggable.LogResponse ve Loggable.IgnoreRequestBody bu alanlar dikkate alınmıyor.

