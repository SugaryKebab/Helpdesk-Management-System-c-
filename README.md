# Helpdesk Yönetim API

Çok kiracılı (multi-tenant) bir yardım masası (helpdesk / ticket) yönetim sistemi için ASP.NET Core 8 ile geliştirilmiş REST API. Roller bazlı erişim kontrolü, JWT kimlik doğrulama ve EF Core üzerinden MySQL persistans katmanı içerir.

---

## İçindekiler

- [Mimari](#mimari)
- [Teknolojiler](#teknolojiler)
- [Klasör Yapısı](#klasör-yapısı)
- [Kurulum](#kurulum)
- [Konfigürasyon](#konfigürasyon)
- [Çalıştırma](#çalıştırma)
- [Veritabanı](#veritabanı)
- [Migration'lar](#migrationlar)
- [Kimlik Doğrulama](#kimlik-doğrulama)
- [Roller ve Yetkiler](#roller-ve-yetkiler)
- [API Endpoint'leri](#api-endpointleri)
- [Örnek Akış](#örnek-akış)
- [Testler](#testler)

---

## Mimari

Klasik 3 katmanlı mimari:

```
Controller  →  Service  →  Repository  →  DbContext (EF Core)
   (HTTP)      (Business)   (Veri erişimi)     (MySQL)
```

- **Controller** sadece HTTP isteklerini parse eder, claim okur, service çağırır, sonucu döner. İş kuralı içermez.
- **Service** iş kurallarını barındırır (örn. "User rolündeki bir kullanıcı sadece kendi ticket'ının yorumlarını görebilir").
- **Repository** EF Core üzerinden veritabanı sorgularını yapar. Service'lerin DbContext'i doğrudan görmesini engeller.
- **DTO'lar** istek/yanıt modelleridir; entity'ler asla doğrudan dışa açılmaz.

---

## Teknolojiler

| Bileşen | Versiyon | Görevi |
|---|---|---|
| .NET | 8.0 | Çalışma zamanı |
| ASP.NET Core Web API | 8.0 | HTTP API çatısı |
| Entity Framework Core | 8.0.8 | ORM |
| Pomelo.EntityFrameworkCore.MySql | 8.0.2 | MySQL sağlayıcısı |
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.8 | JWT doğrulama middleware'i |
| BCrypt.Net-Next | 4.0.3 | Şifre hashleme |
| Swashbuckle.AspNetCore | 6.6.2 | Swagger / OpenAPI |

---

## Klasör Yapısı

```
helpdeskmanagement/
├── Controllers/         # HTTP endpoint'leri
│   ├── AuthController.cs
│   ├── OrganizationsController.cs
│   ├── CategoriesController.cs
│   ├── TeamsController.cs
│   ├── TicketsController.cs
│   └── CommentsController.cs
├── Services/            # İş kuralları
├── Repositories/        # Veri erişim arayüzleri ve implementasyonları
├── Models/              # EF Core entity'leri (Organization, AppUser, Ticket vb.)
├── Data/
│   └── HelpdeskDbContext.cs
├── DTOs/                # İstek / yanıt sınıfları
├── Helpers/             # JwtTokenService, JwtSettings, claim extension'ları
├── Program.cs           # DI, middleware, EF, JWT konfigürasyonu, seed
├── appsettings.json     # Bağlantı dizesi + JWT ayarları
└── helpdeskmanagement.csproj
```

---

## Kurulum

**Gereksinimler:**
- .NET 8 SDK
- MySQL 8.x (veya MariaDB)

**Adımlar:**

```bash
# Bağımlılıkları geri yükle
dotnet restore

# (İsteğe bağlı) ef komutları için global tool
dotnet tool install --global dotnet-ef
```

---

## Konfigürasyon

Tüm ayarlar `appsettings.json` içerisindedir:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=helpdesk;user=root;password=YOUR_PASSWORD;"
  },
  "JwtSettings": {
    "Issuer": "HelpdeskApi",
    "Audience": "HelpdeskClient",
    "SecretKey": "EN_AZ_32_KARAKTERLİK_RASTGELE_GİZLİ_ANAHTAR",
    "ExpiryMinutes": 120
  }
}
```

| Anahtar | Açıklama |
|---|---|
| `ConnectionStrings:DefaultConnection` | MySQL bağlantı dizesi |
| `JwtSettings:Issuer` | Token'ı üreten taraf (`iss` claim'i) |
| `JwtSettings:Audience` | Token'ın hedef kitlesi (`aud` claim'i) |
| `JwtSettings:SecretKey` | HMAC-SHA256 imzalama anahtarı (≥ 32 karakter) |
| `JwtSettings:ExpiryMinutes` | Token geçerlilik süresi |

**Üretim ortamında** `SecretKey` ve `Password` alanlarını ortam değişkenlerine veya `dotnet user-secrets`'a taşıyın. Repo'ya commit etmeyin.

---

## Çalıştırma

> **ÖNEMLİ:** İlk çalıştırmadan önce veritabanını [Migration'lar](#migrationlar) bölümündeki adımlarla oluşturun. Aksi halde uygulama tabloları bulamaz.

```bash
dotnet run --project helpdeskmanagement
```

İlk açılışta `Program.cs` şunları otomatik yapar:

1. Veritabanı yoksa `Database.EnsureCreated()` ile oluşturulur (geliştirme için kolaylık). Üretimde **migration'lar** kullanılmalıdır — aşağıdaki bölüme bakın.
2. `ticket_status` tablosuna `open`, `in_progress`, `resolved`, `closed` kayıtlarını ekler.
3. `priority` tablosuna `low`, `medium`, `high`, `urgent` kayıtlarını ekler.
4. `organization` tablosu boşsa "Default Organization" adında bir kayıt ekler.
5. Bu kaydın GUID'ini konsola yazar:
   ```
   [seed] Default organization id: 6f3d...e91c
   ```

Bu GUID'i kopyalayın — ilk kullanıcıyı kaydederken `orgId` olarak kullanacaksınız.

Swagger UI: **https://localhost:7206/swagger**

---

## Veritabanı

Şema EF Core entity'lerinden türetilir. Ana tablolar:

| Tablo | Amaç |
|---|---|
| `organization` | Çok kiracılılık için kök birim |
| `app_user` | Kullanıcılar (rol enum: SuperAdmin/Admin/Agent/User) |
| `category` | Ticket kategorileri (org bazlı, hiyerarşik) |
| `team` | Takımlar |
| `team_member` | Takım üyelikleri (M:N) |
| `ticket` | Talepler |
| `ticket_comment` | Talep yorumları |
| `ticket_status` | Durum referans tablosu |
| `priority` | Öncelik referans tablosu |

Her satır `org_id` kolonu ile bir kuruluşa bağlıdır. Servisler tüm sorguları `org_id`'ye göre filtreler — bir org'un Admin'i diğer org'un verisini göremez.

---

## Migration'lar

Veritabanı şeması EF Core migration'ları üzerinden yönetilir. Tabloları oluşturmak / güncellemek için bu adımları izleyin.

### Gereksinim — `dotnet-ef` aracı

Migration komutlarını çalıştırabilmek için global tool'u bir kez kurun:

```bash
dotnet tool install --global dotnet-ef
# Zaten kuruluysa güncelleme:
dotnet tool update --global dotnet-ef
```

EF Core 8 ile uyumlu olduğunu doğrulayın:

```bash
dotnet ef --version
# Beklenen: 8.x
```

### Sıfırdan veritabanı oluşturma

Proje klasöründe (`helpdeskmanagement/`) çalıştırın:

```bash
# 1) Initial migration'ı oluştur
dotnet ef migrations add InitialCreate

# 2) Veritabanına uygula (yoksa oluşturur, varsa şemayı günceller)
dotnet ef database update
```

Bu iki komut çalıştıktan sonra MySQL içinde `helpdesk` veritabanı + tüm tablolar (`organization`, `app_user`, `category`, `team`, `team_member`, `ticket`, `ticket_comment`, `ticket_status`, `priority`) oluşur. Ayrıca EF, hangi migration'ların uygulandığını takip etmek için `__EFMigrationsHistory` adlı bir tablo da yaratır.

### Yeni bir model değişikliği yaptığınızda

Bir entity'ye alan eklediğinizde ya da yeni entity tanımladığınızda:

```bash
# Migration'a anlamlı bir isim verin (örn. yapılan değişikliği özetleyen)
dotnet ef migrations add AddTicketEstimatedHours

# Üretilen migration'ı veritabanına uygula
dotnet ef database update
```

### Faydalı komutlar

| Komut | Görevi |
|---|---|
| `dotnet ef migrations list` | Var olan migration'ları listeler, hangileri uygulanmış gösterir |
| `dotnet ef migrations remove` | Henüz veritabanına uygulanmamış son migration'ı siler |
| `dotnet ef database update <MigrationAdı>` | Belirli bir migration'a kadar geri / ileri taşır |
| `dotnet ef database update 0` | Tüm migration'ları geri alır (boş veritabanı) |
| `dotnet ef migrations script` | Migration'lar için ham SQL üretir (üretim deploy'u için) |
| `dotnet ef dbcontext info` | DbContext'in algılanan ayarlarını gösterir |

### Birden fazla projeye sahipseniz

Eğer çözümünüzde DbContext başka bir projede ise:

```bash
dotnet ef migrations add InitialCreate \
  --project helpdeskmanagement \
  --startup-project helpdeskmanagement
```

### Migration'lar nereye kaydedilir

`dotnet ef migrations add` çalıştırıldığında otomatik olarak proje içinde bir `Migrations/` klasörü oluşturulur ve her migration için iki dosya yaratılır:
- `<timestamp>_<isim>.cs` — `Up()` ve `Down()` metodları
- `<timestamp>_<isim>.Designer.cs` — model snapshot bilgileri
- `HelpdeskDbContextModelSnapshot.cs` — güncel model durumu

Bu dosyaları **mutlaka commit edin**. Üretim ortamı bu dosyalardan şemayı türetir.

### Üretim ortamında

`Database.EnsureCreated()` kullanmayın — migration history'sini bilmez ve şema değişikliklerini takip edemez. Bunun yerine:

**Seçenek 1: Açılışta otomatik uygulamak** ([Program.cs](Program.cs) içindeki `EnsureCreated()` çağrısını şununla değiştirin):

```csharp
db.Database.Migrate();
```

**Seçenek 2: Deploy adımı olarak el ile çalıştırmak (önerilen):**

```bash
dotnet ef database update --connection "server=...;database=...;user=...;password=..."
```

Veya CI/CD pipeline'ında bir SQL script üretip onu çalıştırmak:

```bash
dotnet ef migrations script -o migration.sql --idempotent
mysql -u root -p helpdesk < migration.sql
```

`--idempotent` bayrağı, üretilen script'i daha önce uygulanmış migration'ları atlayacak şekilde güvenli hale getirir.

---

## Kimlik Doğrulama

JWT Bearer şeması kullanılır.

**Token üretimi** ([Helpers/JwtTokenService.cs](Helpers/JwtTokenService.cs)):
- Algoritma: `HS256` (HMAC-SHA256)
- İmzalanan claim'ler: `sub` (userId), `email`, `org_id`, `role`, `jti`, `exp`, `iss`, `aud`
- Süre: `JwtSettings:ExpiryMinutes` (varsayılan 120 dakika)

**Token kullanımı** — istemci her korumalı isteğe şu header'ı ekler:

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

**Doğrulama** — `JwtBearer` middleware her istekte:
1. İmzayı `SecretKey` ile yeniden hesaplar, eşleşmiyorsa reddeder.
2. `iss`, `aud`, `exp` kontrolü yapar.
3. Geçerliyse `HttpContext.User`'a claim'leri yükler.

**Şifreler** `BCrypt.Net.BCrypt.HashPassword` ile hashlenir, `Verify` ile karşılaştırılır. Düz metin olarak hiçbir yerde saklanmaz.

---

## Roller ve Yetkiler

| Rol | Yetki |
|---|---|
| `SuperAdmin` | `organization` tablosu üzerinde tam CRUD + arama |
| `Admin` | Categories, Teams (üye yönetimi dahil), Tickets (oluşturma, okuma, güncelleme, silme, atama), Comments (oluşturma, okuma, silme) |
| `Agent` | Tickets (oluşturma, tüm kuruluş ticket'larını okuma), Comments (oluşturma, okuma) |
| `User` | Tickets (oluşturma, sadece kendi ticket'larını okuma), Comments (kendi ticket'ında oluşturma ve okuma) |

Yetkilendirme controller seviyesinde `[Authorize(Roles = "...")]` ile uygulanır. Ek olarak service katmanı, `User` rolünün başkasının ticket'ını yorumlayamayacağı gibi ince taneli kuralları uygular.

---

## API Endpoint'leri

Tüm endpoint'ler `/api` ön ekiyle servis edilir. Aksi belirtilmedikçe tüm istekler `Content-Type: application/json` ve `Authorization: Bearer <token>` gerektirir.

### Auth — `/api/auth`

| Method | Path | Yetki | Açıklama |
|---|---|---|---|
| POST | `/api/auth/register` | Anonim | Yeni kullanıcı kaydı + JWT döner |
| POST | `/api/auth/login` | Anonim | Email/şifre ile giriş + JWT döner |

**`POST /api/auth/register` body:**
```json
{
  "orgId": "6f3d...e91c",
  "email": "admin@firma.com",
  "password": "Sifre123",
  "firstName": "Ali",
  "lastName": "Yılmaz",
  "userRole": "Admin"
}
```

**Yanıt (200):**
```json
{
  "token": "eyJhbGc...",
  "expiresAt": "2026-04-21T14:30:00Z",
  "userId": "...",
  "orgId": "...",
  "email": "admin@firma.com",
  "role": "Admin",
  "fullName": "Ali Yılmaz"
}
```

---

### Organizations — `/api/organizations`  *(yalnızca SuperAdmin)*

| Method | Path | Açıklama |
|---|---|---|
| POST | `/api/organizations` | Yeni kuruluş oluşturur |
| GET | `/api/organizations` | Tüm kuruluşları listeler |
| GET | `/api/organizations/search?keyword=` | İsme göre arar (LIKE) |
| GET | `/api/organizations/{id}` | Tekil kuruluş |
| PUT | `/api/organizations/{id}` | Kuruluş günceller |
| DELETE | `/api/organizations/{id}` | Kuruluş siler |

**POST/PUT body:** `{ "name": "Acme Corp" }`

---

### Categories — `/api/categories`  *(yalnızca Admin)*

Tüm istekler kullanıcının token'ındaki `org_id` ile sınırlandırılır.

| Method | Path | Açıklama |
|---|---|---|
| POST | `/api/categories` | Yeni kategori |
| GET | `/api/categories` | Kuruluştaki tüm kategoriler |
| GET | `/api/categories/{id}` | Tekil kategori |
| PUT | `/api/categories/{id}` | Kategori günceller |
| DELETE | `/api/categories/{id}` | Kategori siler |

**POST/PUT body:**
```json
{ "name": "Donanım", "parentId": null }
```
`parentId` ile alt kategori oluşturulabilir.

---

### Teams — `/api/teams`  *(yalnızca Admin)*

| Method | Path | Açıklama |
|---|---|---|
| POST | `/api/teams` | Yeni takım |
| GET | `/api/teams` | Kuruluştaki tüm takımlar |
| GET | `/api/teams/{id}` | Tekil takım (üye listesiyle) |
| PUT | `/api/teams/{id}` | Takım adını günceller |
| DELETE | `/api/teams/{id}` | Takım siler |
| POST | `/api/teams/{id}/members` | Takıma üye ekler |
| DELETE | `/api/teams/{id}/members/{userId}` | Takımdan üye çıkarır |

**POST `/{id}/members` body:** `{ "userId": "uuid" }`

---

### Tickets — `/api/tickets`

| Method | Path | Yetki | Açıklama |
|---|---|---|---|
| POST | `/api/tickets` | Admin, Agent, User | Yeni ticket oluşturur |
| GET | `/api/tickets` | Admin, Agent | Kuruluştaki tüm ticket'lar |
| GET | `/api/tickets/my` | Admin, Agent, User | Kullanıcının kendi açtığı ticket'lar |
| GET | `/api/tickets/{id}` | Admin, Agent, User | Tekil ticket (User sadece kendininkini görebilir, aksi halde 403) |
| PUT | `/api/tickets/{id}` | Admin | Ticket günceller |
| POST | `/api/tickets/{id}/assign` | Admin | Ticket'ı kullanıcıya/takıma atar |
| DELETE | `/api/tickets/{id}` | Admin | Ticket siler |

**POST body:**
```json
{
  "subject": "VPN bağlanmıyor",
  "body": "Sabah saatlerinde sürekli koparıyor",
  "priorityId": 3,
  "categoryId": null,
  "isInternal": false
}
```

**PUT body** (tüm alanlar opsiyonel):
```json
{
  "subject": "...",
  "body": "...",
  "statusId": 2,
  "priorityId": 3,
  "categoryId": "...",
  "isInternal": false
}
```

**POST `/{id}/assign` body:**
```json
{ "assignedUserId": "uuid", "assignedTeamId": null }
```
Boş bırakmak atamayı kaldırır.

**Status ID'leri:** `1=open`, `2=in_progress`, `3=resolved`, `4=closed`
**Priority ID'leri:** `1=low`, `2=medium`, `3=high`, `4=urgent`

---

### Comments — `/api/comments`

| Method | Path | Yetki | Açıklama |
|---|---|---|---|
| POST | `/api/comments` | Admin, Agent, User | Yeni yorum (User sadece kendi ticket'ına ekleyebilir) |
| GET | `/api/comments/ticket/{ticketId}` | Admin, Agent, User | Ticket'ın yorumları (User için `isInternal` olanlar gizlenir) |
| DELETE | `/api/comments/{id}` | Admin | Yorum siler |

**POST body:**
```json
{
  "ticketId": "uuid",
  "body": "Sorunu inceliyorum.",
  "isInternal": false
}
```

---

## Örnek Akış

```bash
# 1) Backend'i başlat
dotnet run

# Konsol çıktısı:
# [seed] Default organization id: 6f3d...e91c

# 2) Bu org içinde bir Admin kullanıcı oluştur
curl -X POST https://localhost:7206/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "orgId": "6f3d...e91c",
    "email": "admin@firma.com",
    "password": "Sifre123",
    "firstName": "Ali",
    "lastName": "Yılmaz",
    "userRole": "Admin"
  }'

# Yanıttan token'ı al, sonraki isteklerde kullan
TOKEN="eyJhbGc..."

# 3) Bir ticket oluştur
curl -X POST https://localhost:7206/api/tickets \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{ "subject": "Test", "body": "Test body", "priorityId": 2 }'

# 4) Kuruluştaki tüm ticket'ları listele
curl https://localhost:7206/api/tickets \
  -H "Authorization: Bearer $TOKEN"
```

---

## Testler

```bash
dotnet test ../helpdeskmanagement.Tests
```

`xUnit` + `Moq` + `FluentAssertions` ile yazılmış 52 birim test her controller'ın her endpoint'ini kapsar.

---

## HTTP Statüleri

| Kod | Anlam |
|---|---|
| 200 OK | Başarılı GET / PUT / POST (veri dönen) |
| 201 Created | Yeni kaynak oluşturuldu (POST sonucu) |
| 204 No Content | Başarılı DELETE |
| 400 Bad Request | Geçersiz istek (örn. eksik alan) |
| 401 Unauthorized | Token yok / geçersiz / süresi dolmuş |
| 403 Forbidden | Token geçerli ama rol yetersiz |
| 404 Not Found | Kaynak bulunamadı veya org dışı |
| 409 Conflict | Email zaten kayıtlı, vb. |

---

## Güvenlik Notları

- `JwtSettings:SecretKey` üretimde mutlaka ortam değişkeniyle override edilmeli, repo'ya gerçek değer commitlenmemeli.
- HTTPS her zaman aktif (`UseHttpsRedirection`).
- Şifreler BCrypt ile hashlenir; veritabanına düz metin yazılmaz.
- Tüm sorgular `org_id` ile filtrelendiği için kullanıcılar başka kuruluşların verisine erişemez.
- JWT stateless'tır — logout sunucu tarafında token'ı geçersizleştirmez. Hassas senaryolar için kısa ömürlü access + refresh token deseni önerilir (bu projede yok).
