# Architecture

> Bootstrap kararlarıdır (2026-12-15). Agent'lar planlamadan önce bu dosyayı okur.

## System overview
LeaveManager, çalışanların izin talebi oluşturduğu, yöneticilerin bu talepleri onayladığı ya da
reddettiği bir **kurs demosudur**. Tek bir çözümden oluşan, **domain merkezli katmanlı bir monolittir**:
saf C# bir domain katmanı, onu HTTP üzerinden sunan bir ASP.NET Core Minimal API ve API'yi yalnızca
HTTP + paylaşılan sözleşmelerle çağıran bir Blazor WebAssembly istemcisi. Neden: kurulumu yalnızca
.NET SDK gerektirir (SQLite, Docker yok), iş kuralları framework'süz test edilir ve sınırlar proje
referanslarıyla derleyici tarafından zorlanır.

**Stack:** .NET 10 (LTS, `global.json` ile sabit) · C# · ASP.NET Core Minimal API · EF Core + SQLite ·
Blazor WebAssembly · xUnit + bUnit. Sürümler `docs/conventions.md` "Language & framework versions".

## Modules / components and ownership

| Module | Single responsibility | Owns |
|---|---|---|
| `src/LeaveManager.Domain` | İş kuralları (BR-1…BR-9), entity'ler, durum geçişleri, iş günü hesabı | İzin talebi, izin bakiyesi, çalışan–yönetici ilişkisi kavramları |
| `src/LeaveManager.Contracts` | API ile istemci arasındaki DTO'lar ve paylaşılan enum'lar (`LeaveType`, `LeaveStatus`) | Tel üzerindeki veri biçimi; iş mantığı yok |
| `src/LeaveManager.Api` | Minimal API endpoint'leri, kimlik doğrulama ve yetkilendirme, EF Core `DbContext` ve migration'lar | Kalıcı veri (SQLite), kullanıcı kimlikleri |
| `src/LeaveManager.Web` | Blazor WebAssembly arayüzü | Yalnızca ekran durumu |
| `tests/LeaveManager.Domain.Tests` | Domain birim testleri | — |
| `tests/LeaveManager.Api.Tests` | `WebApplicationFactory` ile entegrasyon testleri | — |
| `tests/LeaveManager.Web.Tests` | bUnit bileşen testleri | — |

`LeaveManager.Api` içi feature klasörlerine bölünür: `Features/LeaveRequests`, `Features/Balances`, …
Her feature kendi endpoint'lerini, isteklerini ve sorgularını içerir.

## Communication rules
- `Web` → `Api`: yalnızca HTTP (JSON), tipler `Contracts`'tan. Başka kanal yok.
- `Web` bağımsız bir Blazor WebAssembly uygulamasıdır (kendi sunucusunda); `Api` onu barındırmaz — bu bir
  `Api → Web` referansı isterdi. Tarayıcıdan çağrıya `Api` yalnızca yapılandırılan kökenlere CORS ile izin verir
  (`Cors:AllowedOrigins`) — from spec 0001.
- `Api` → `Domain`: doğrudan metot çağrısı. Domain metotları `Result`/`Result<T>` döndürür;
  `Api` bunu ProblemDetails'e çevirir (`docs/conventions.md` "Error handling").
- Feature'lar arası: ortak davranış `Domain`'e taşınır; bir feature diğerinin iç tiplerini çağırmaz.
- Mesaj kuyruğu, event bus, arka plan işi yok.

## Forbidden dependencies (make them testable)
İzin verilen proje referansları: `Api → Domain, Contracts` · `Web → Contracts` · test projeleri → test
ettikleri proje (+ `Contracts`). Gerisi yasaktır:
1. `LeaveManager.Domain` hiçbir projeye ve EF Core, ASP.NET Core veya başka bir altyapı paketine
   referans vermez. *(Proje referansıyla zorlanır — ihlal derlemeyi kırar.)*
2. `LeaveManager.Web`, `Domain`'e veya `Api`'ye referans vermez; sunucuyla yalnızca `Contracts` + HTTP
   üzerinden konuşur. Yetki kuralları (BR-5) istemcide değil sunucuda uygulanır. *(Proje referansıyla zorlanır.)*
3. `LeaveManager.Contracts` hiçbir projeye referans vermez ve iş mantığı içermez. *(Proje referansı + review.)*
4. Bir `Api/Features/<X>` klasörü başka bir `Features/<Y>` klasörünün iç tiplerini kullanmaz. *(Review.)*

## Deliberately out of scope
- Resmi tatiller, yarım gün izin, izin devri (BR-1, BR-8 — sonraki sürüm).
- Admin/İK rolü, kullanıcı yönetimi ekranı (demo kullanıcıları seed edilir).
- E-posta/bildirim, raporlama, dosya ekleri.
- Çoklu kiracı, yatay ölçekleme, mikroservisler, gerçek kimlik sağlayıcısı (Entra ID vb.).
