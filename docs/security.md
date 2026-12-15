# Security

> Bootstrap kararlarıdır (2026-12-15). Agent'lar her planda ve review'da bu temel kurallara uyar.
> Hassas alan: **Kimlik ve yetki** (`docs/domain.md`).

## Secrets
- Secrets never enter the repo, specs, prompts, or chat. `.env` is gitignored; provide `.env.example`.
- Agents never print secret values, even when debugging.
- `appsettings*.json` dosyalarında sır tutulmaz. Geliştirmede `dotnet user-secrets`, CI'da ortam
  değişkenleri kullanılır. Demo kullanıcı şifreleri de user-secrets'tan gelir.

## Input & output
- Her girdi **API sınırında** doğrulanır: tip, zorunlu alan, uzunluk (açıklama ve ret gerekçesi
  ≤ 500 karakter), tarih biçimi. Geçersiz girdi → 400 ProblemDetails. Domain değişmezlerini ayrıca korur.
- Veri erişimi yalnızca EF Core LINQ ile; ham SQL gerekiyorsa yalnızca parametreli
  (`FromSql` interpolasyonu). **String birleştirmeyle SQL yasak.**
- Blazor çıktıyı otomatik encode eder; **`MarkupString` kullanımı yasak.**
- Hata yanıtlarında stack trace, exception mesajı, SQL, iç tip adı yok (`docs/conventions.md` "Error handling").
- Log'larda şifre, token veya tam istek gövdesi yazılmaz.

## AuthN / AuthZ
- **Kimlik doğrulama:** ASP.NET Core Identity + `MapIdentityApi` bearer token. Kendi şifre/token kodumuzu
  yazmayız. Demo kullanıcıları (2 Yönetici, 4 Çalışan) yalnızca **Development** ortamında seed edilir.
- **Varsayılan olarak her şey kapalı:** `FallbackPolicy = RequireAuthenticatedUser`. Anonim erişim
  yalnızca açıkça işaretlenen uç noktalarda (login/token yenileme) vardır.
- **Yetki her zaman sunucuda** kontrol edilir. Blazor'da buton gizlemek yalnızca kullanıcı deneyimidir,
  güvenlik değildir.
- **BR-5 kaynak bazlı kontrol:** onay/ret yapan kullanıcı, talep sahibinin kayıtlı Yöneticisi olmalı ve
  talep sahibi olmamalı; aksi halde 403. Kimlik her zaman token'dan okunur, istek gövdesinden asla.
- **Görünürlük:** Çalışan yalnızca kendi taleplerini ve bakiyesini, Yönetici ayrıca ekibininkileri görür.
  Başkasının kaydı istenirse **404** (403 değil) — kaydın varlığı sızmaz.
- Yetki kurallarının her biri API entegrasyon testiyle kanıtlanır (`docs/testing.md` "What must be tested").

## Dependencies
- Yeni bir NuGet paketi **planda gerekçesiyle listelenir**; plan onayı paket onayıdır.
- Kabul: Microsoft paketleri ve yaygın, aktif bakımı yapılan, **MIT / Apache-2.0 / BSD** lisanslı paketler.
  Red: ticari/kısıtlı lisanslar (ör. FluentAssertions 8+) ve kopyalayıcı lisanslar (GPL/AGPL).
- Sürümler merkezi olarak `Directory.Packages.props` ile sabitlenir.
- Full profilde `dotnet list package --vulnerable --include-transitive`; bilinen bir açık check'i kırmızı yapar.

## Review lens
Security is a mandatory dimension of every independent review (see `prompts/review.md`), not a
separate afterthought phase.
