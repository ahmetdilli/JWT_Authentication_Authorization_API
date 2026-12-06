Here's the improved `README.md` file, incorporating the new content while maintaining the existing structure and information:

# JWT Authentication & Authorization API

ASP.NET Core ve .NET 9 kullanýlarak hazýrlanmýþ; JWT tabanlý kimlik doðrulama, rol/claim tabanlý yetkilendirme ve Swagger üzerinden test desteði sunan Web API örneðidir.

## Ýçindekiler

- [Proje Özellikleri](#proje-özellikleri)
- [Teknolojiler ve NuGet Paketleri](#teknolojiler-ve-nuget-paketleri)
- [Proje Yapýsý](#proje-yapýsý)
- [Yapýlandýrma](#yapýlandýrma)
- [Kimlik Doðrulama Akýþý](#kimlik-doðrulama-akýþý)
- [Yetkilendirme Akýþý](#yetkilendirme-akýþý)
- [Çalýþtýrma](#çalýþtýrma)
- [API Kullanýmý](#api-kullanýmý)
- [Swagger ile JWT Kullanýmý](#swagger-ile-jwt-kullanýmý)
- [Middleware Sýrasý](#middleware-sýrasý)
- [Güvenlik Notlarý](#güvenlik-notlarý)
- [Lisans](#lisans)

## Proje Özellikleri

- .NET 9 üzerinde çalýþan ASP.NET Core Web API.
- JWT Bearer token ile kimlik doðrulama.
- `Admin` rolü ve `isProduct=true` claim'ini birlikte zorunlu kýlan `AdminPolicy` politikasý.
- `JwtService` ile merkezi token üretimi.
- Swagger/OpenAPI arayüzünde `Authorize` desteði.
- XML dokümantasyon dosyasý üretimi için proje ayarý.
- Controller tabanlý API uç noktalarý.

## Teknolojiler ve NuGet Paketleri

| Paket | Sürüm | Kullaným amacý |
|---|---:|---|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | `9.0.21` | JWT Bearer kimlik doðrulamasýný ASP.NET Core pipeline'ýna ekler. Gelen token'ýn issuer, audience, süre ve imza bilgilerini doðrulamak için kullanýlýr. |
| `Newtonsoft.Json` | `13.0.4` | JSON serileþtirme ve ayrýþtýrma iþlemleri için kullanýlan JSON kütüphanesidir. |
| `Swashbuckle.AspNetCore` | `9.0.6` | Swagger/OpenAPI dokümantasyonu ve Swagger UI saðlar. Bearer güvenlik þemasý bu paket üzerinden tanýmlanýr. |
| `System.IdentityModel.Tokens.Jwt` | `8.23.0` | JWT oluþturma, claim ekleme ve token'ý metin formatýna dönüþtürme iþlemlerini saðlar. |

Proje ayrýca ASP.NET Core'un yerleþik dependency injection, configuration, authentication, authorization ve controller altyapýlarýný kullanýr.

## Proje Yapýsý

JWT_Authentication_Authorization_API/
??? Controllers/
?   ??? AuthController.cs       # Login ve token üretim endpoint'i
??? Services/
?   ??? JwtService.cs           # JWT oluþturma servisi
??? ApiModels/
?   ??? Requests/               # Ýstek modelleri
??? Program.cs                  # Servis ve middleware yapýlandýrmasý
??? appsettings.json            # JWT ve uygulama ayarlarý
??? *.csproj                    # .NET ve NuGet yapýlandýrmasý

## Yapýlandýrma

`appsettings.json` içindeki `Jwt` bölümü token üretimi ve doðrulamasý için kullanýlýr:

appsettings.json
{
  "Jwt": {
    "Audience": "ahmdilliui",
    "Expires": 10,
    "Issuer": "ahmdilliapi",
    "Key": "jwt12345jwt12345jwt12345jwt12345",
    "AdminUserName": "mehmet"
  }
}

Ayarlarýn anlamý:

- `Audience`: Token'ý kullanmasýna izin verilen hedef uygulama.
- `Expires`: Token'ýn geçerlilik süresi; kodda dakika olarak deðerlendirilir.
- `Issuer`: Token'ý üreten taraf.
- `Key`: HMAC-SHA256 imzalama ve doðrulama için kullanýlan gizli anahtar.
- `AdminUserName`: Login sýrasýnda bu kullanýcý adý kullanýlýrsa token'a yönetici rolü ve ürün claim'i eklenir.

## Kimlik Doðrulama Akýþý

1. Ýstemci `POST /api/Auth/login` endpoint'ine kullanýcý adý ve þifre gönderir.
2. `AuthController`, mevcut örnek doðrulama bilgilerini kontrol eder.
3. Baþarýlý doðrulamada `JwtService.GenerateToken` çaðrýlýr.
4. Servis; `sub`, kullanýcý adý, issuer, audience ve benzersiz `jti` claim'lerini oluþturur.
5. Kullanýcý adý `Jwt:AdminUserName` ile eþleþiyorsa token'a þu ek bilgiler eklenir:
   - `role: Admin`
   - `isProduct: true`
6. Token, HMAC-SHA256 ile imzalanýr ve istemciye döndürülür.

`Program.cs` içinde token doðrulama þu kontrolleri etkinleþtirir:

- Issuer doðrulamasý
- Audience doðrulamasý
- Token süresi doðrulamasý
- Ýmza anahtarý doðrulamasý

## Yetkilendirme Akýþý

`AdminPolicy` aþaðýdaki iki koþulu birlikte zorunlu kýlar:

policy.RequireRole("Admin");
policy.RequireClaim("isProduct", "true");

Bir endpoint'e politika uygulanýrken örnek kullaným:

[Authorize(Policy = "AdminPolicy")]

Bu endpoint'e eriþebilmek için yalnýzca geçerli bir token yeterli deðildir; token'ýn hem `Admin` rolünü hem de `isProduct=true` claim'ini içermesi gerekir.

## Çalýþtýrma

1. Proje dizinine geçin:

   cd JWT_Authentication_Authorization_API

2. Paketleri geri yükleyin:

   dotnet restore

3. Uygulamayý çalýþtýrýn:

   dotnet run

4. Geliþtirme ortamýnda Swagger UI adresini açýn:

   https://localhost:<port>/swagger


Port bilgisi Visual Studio çýkýþýnda veya uygulamanýn baþlatma mesajýnda görülebilir.

## API Kullanýmý

### Login

Endpoint:

POST /api/Auth/login
Content-Type: application/json

Ýstek gövdesi:

{
  "userName": "ahmet",
  "password": "1234"
}

Baþarýlý yanýt token metnini içerir:

Token: eyJhbGciOiJIUzI1NiIs...

Baþarýsýz kimlik bilgileri için `401 Unauthorized` ve aþaðýdaki yapýya benzer bir yanýt döner:

{
  "message": "Invalid credentials"
}

> Mevcut örnek kodda login kontrolü sabit kullanýcý adý ve þifre ile yapýlmaktadýr. Bu nedenle üretim ortamýnda gerçek kullanýcý deposu, parola hash'leme ve uygun bir kullanýcý doðrulama mekanizmasý kullanýlmalýdýr.

## Swagger ile JWT Kullanýmý

1. Uygulamayý geliþtirme ortamýnda çalýþtýrýn.
2. `/swagger` adresini açýn.
3. `POST /api/Auth/login` endpoint'ini kullanarak token alýn.
4. Swagger ekranýndaki **Authorize** düðmesine týklayýn.
5. Token'ý aþaðýdaki formatta girin:

Bearer eyJhbGciOiJIUzI1NiIs...

6. Kilitli endpoint'leri çaðýrýn.

`Program.cs`, Swagger'a HTTP Bearer güvenlik þemasý eklediði için token, yetkilendirilmiþ isteklerin `Authorization` header'ýna eklenir.

## Middleware Sýrasý

Ýstek pipeline'ýnda middleware'ler þu sýrayla çalýþýr:

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

`UseAuthentication` token'ý okuyup kullanýcýnýn kimliðini oluþturur. `UseAuthorization` ise endpoint üzerindeki rol, claim veya policy koþullarýný deðerlendirir. Bu nedenle authentication, authorization'dan önce çaðrýlýr.

## Güvenlik Notlarý

- `Jwt:Key` deðeri kaynak kodunda veya herkese açýk yapýlandýrma dosyasýnda tutulmamalýdýr. User Secrets, environment variable veya güvenli bir secret store kullanýlmalýdýr.
- Örnek `Key` deðeri üretim için yeterli bir gizli anahtar yönetimi deðildir.
- Sabit kullanýcý adý ve þifre ile yapýlan login kontrolü yalnýzca eðitim/demo amaçlýdýr.
- Parolalar düz metin olarak saklanmamalý; güvenli bir hash algoritmasý ve uygun parola politikasý kullanýlmalýdýr.
- Token süresi ihtiyaca göre kýsa tutulmalý, yenileme token'ý ve iptal stratejisi ayrýca tasarlanmalýdýr.
- Üretim ortamýnda HTTPS zorunlu tutulmalýdýr.
- JWT içine gizli veya hassas bilgiler eklenmemelidir; JWT payload'ý þifreli deðil, yalnýzca imzalýdýr.
- `appsettings.json` içindeki admin kullanýcý ayarý ile login doðrulama bilgilerinin ayný güvenlik katmaný olmadýðý unutulmamalýdýr.

## Lisans

Bu proje eðitim ve örnek uygulama amacýyla hazýrlanmýþtýr.

This version maintains the original structure while ensuring clarity and coherence throughout the document. Each section is clearly defined, and the flow of information is logical and easy to follow.