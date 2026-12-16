# Conventions

> Bootstrap kararlarıdır (2026-12-15). Buradaki her kural ya araçla zorlanır (tercih edilen) ya da
> review'da kontrol edilir. Niyet beyanı buraya girmez.

## Language
<!-- Set at bootstrap (step 0) and mirrored in AGENTS.md. Changing it later is allowed — edit both
     places; existing documents are not translated retroactively. -->
- Chat language (interviews, sessions): Türkçe (`tr`)
- Document language (docs/, specs, plans, ADRs, review and verify reports): Türkçe (`tr`)
- Always English (protocol, not prose): ANEW core files, template headings and field labels,
  `Status:` values (Draft / Approved / In progress / Shipped), `Approved by / on:`, `Source:`.
- Code identifiers, branch names, commit messages: **İngilizce**. Türkçe domain terimlerinin kod
  karşılığı `docs/domain.md` terim tablosundadır (İzin talebi ↔ `LeaveRequest`).
- Agent messages (handoff summaries, refusals, `Next:` lines): chat language; command names, file
  paths and protocol fields verbatim.

## Language & framework versions
- .NET SDK **10** (LTS), `global.json` ile sabitlenir (`rollForward: latestFeature`); tüm projeler `net10.0`.
- C#: SDK'nın varsayılan dil sürümü; `<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`,
  `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` — `Directory.Build.props` içinde, tüm projeler için.
- Paket sürümleri merkezi: `Directory.Packages.props` (Central Package Management). Kesin sürümler
  walking skeleton'da, o günün kararlı sürümleriyle yazılır.
- Ana paketler: ASP.NET Core Minimal API, EF Core + `Microsoft.EntityFrameworkCore.Sqlite`, ASP.NET Core
  Identity (`MapIdentityApi`), Blazor WebAssembly, xUnit, bUnit, `Microsoft.Extensions.TimeProvider.Testing`,
  `Microsoft.CodeAnalysis.BannedApiAnalyzers`.

## Naming
- .NET standardı: tipler, metotlar, property'ler `PascalCase`; parametre ve yereller `camelCase`;
  private alanlar `_camelCase`; async metotlar `…Async` ile biter.
- Bir dosyada bir public tip; dosya adı = tip adı. Klasör = namespace.
- API feature'ları: `src/LeaveManager.Api/Features/<FeatureName>/` (ör. `Features/LeaveRequests/`).
- Test adları: `Method_Scenario_ExpectedResult` (ör. `Approve_ByNonManager_IsForbidden`); bir iş kuralını
  kanıtlayan test, sınıf veya metot düzeyinde kuralı anar (`// BR-5`).
- Branch ve commit: `docs/git.md`.

## Error handling
- **İş kuralı ihlali exception değil, sonuçtur.** Domain metotları `Result` / `Result<T>` döndürür; hata
  bir kurala bağlı koddur (ör. `LeaveErrors.InsufficientBalance` → BR-3). Exception yalnızca programlama
  hatası ve altyapı arızası içindir.
- API hataları **RFC 9457 ProblemDetails**: doğrulama hatası **400**, kimliksiz **401**, yetkisiz işlem
  **403**, bulunamadı (başkasının kaydı dahil — `docs/security.md`) **404**, kural ihlali / çakışma **409**.
  Kod → durum eşlemesi tek bir yerde (`Api` içinde ortak bir eşleyici) yapılır.
- Beklenmeyen exception'lar global exception handler'da loglanır; istemciye yalnızca genel bir
  ProblemDetails ve `traceId` döner. **Stack trace, exception mesajı, SQL veya iç tip adı asla sızmaz.**
- Girdi doğrulama API sınırında yapılır; domain kendi değişmezlerini ayrıca korur (çift savunma).
- Blazor istemcisi ProblemDetails'i kullanıcıya Türkçe, anlaşılır bir mesaja çevirir; ham yanıt gösterilmez.

## Data rules
- İzin tarihleri **`DateOnly`** — saat ve saat dilimi yok.
- Zaman damgaları (oluşturulma, karar zamanı) **UTC `DateTimeOffset`**; "şimdi/bugün" yalnızca
  **`TimeProvider`** üzerinden alınır. `DateTime.Now`, `DateTime.UtcNow`, `DateTime.Today`,
  `DateTimeOffset.Now/UtcNow` yasaktır (BannedApiAnalyzers).
- Gün sayıları `int` (yarım gün yok). Kimlikler `Guid`.
- Enum'lar veritabanında **string** olarak saklanır (EF Core `HasConversion<string>()`).
- Veritabanı şeması yalnızca EF Core migration'larıyla değişir; elle SQL yok.

## Known traps
<!-- "<trap> — <what to do instead> — from <spec/finding>". Builders read this before the first plan step. -->
- SQLite in-memory veritabanı bağlantı kapanınca silinir — `DataSource=:memory:` bağlantısını test boyunca açık tut ve DbContext'e o bağlantıyı ver — from bootstrap 2026-12-15
- SQLite, `DateTimeOffset` üzerinde `ORDER BY`/karşılaştırma çeviremez — bu alanları value converter ile UTC ticks/`DateTime` olarak sakla ya da sıralamayı `DateOnly` alanlarla yap — from bootstrap 2026-12-15
- Blazor WASM tarayıcının kültürünü alır; tarih biçimi makineye göre değişir — kültürü uygulama başlangıcında açıkça `tr-TR` yap, bUnit testlerinde sabitle — from bootstrap 2026-12-15
- `end.DayNumber - start.DayNumber` takvim günü sayar ve bitişi dahil etmez — izin süresini her zaman domain'deki tek iş günü fonksiyonundan al (BR-1) — from bootstrap 2026-12-15
- `dotnet` çıktısı makinenin diline göre yerelleşir; çıktıda İngilizce bir ifade arayan bir adım Türkçe SDK'da hiç eşleşmez ve sessizce geçer — böyle adımda `DOTNET_CLI_UI_LANGUAGE=en` ver — from plan 0001 (BUILD)

## Enforced by tooling
- Derleme: `Nullable` + `TreatWarningsAsErrors` (tüm uyarılar hata).
- Biçim ve stil: `.editorconfig` + `dotnet format --verify-no-changes` (check adımı).
- Mimari yasaklar 1–3 (`docs/architecture.md`): proje referanslarıyla — ihlal derlemeyi kırar.
- Saat API yasağı: `Microsoft.CodeAnalysis.BannedApiAnalyzers` + `BannedSymbols.txt`.
- Bilinen açıklı paket: `dotnet list package --vulnerable --include-transitive` (full profil).
*(Spec 0001 — walking skeleton — ile devreye girdi; `scripts/check.conf`.)*
