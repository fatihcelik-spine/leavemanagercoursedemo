# Spec 0001 — Walking skeleton

- Status: In progress
- Mode: lite
- Plan: `specs/plans/0001-plan.md`
- Self-critique: done

## Intent
LeaveManager kursunun geliştiricileri ve eğitmeni, iş özelliklerine (izin talebi, onay, bakiye)
başlamadan önce uçtan uca çalışan en ince dilimi istiyor: tarayıcıdaki arayüz sunucuya, sunucu
veritabanına ulaşıyor ve sonuç ekranda görünüyor. Başarı, yalnızca .NET 10 SDK kurulu temiz bir
makinede tek komutla (`./scripts/check`) her şeyin derlenip test edilmesi ve uygulama
açıldığında ana sayfanın "sistem çalışıyor" demesidir; bootstrap'te plan olarak bırakılan
doğrulama adımları ve araç kuralları bu spec ile devreye girer. Bilinçli olarak YAPILMAYAN:
oturum açma ve kullanıcılar, izin talebi, onay/ret, bakiye ve bunlara ait hiçbir iş kuralı
(BR-1…BR-9) — bunlar sonraki spec'lerdir.

## Requirements
1. **Sistem durumu.** Uygulama, sunucunun çalışıp çalışmadığını ve veritabanına erişip
   erişemediğini kullanıcıya söyleyebilir. Veritabanı erişimi gerçekten denenir; varsayılmaz.
   "Veritabanı erişilemiyor" yanıtı, sunucuya ulaşılamamasından veya beklenmeyen bir yanıttan
   istemci tarafından ayırt edilebilir.
2. **Durum herkese açık.** Sistem durumu oturum açmadan görülebilir ve yalnızca "çalışıyor /
   erişilemiyor" bilgisini verir; uygulamanın sürüm numarası (ör. `0.1.0`) dışında hiçbir iç detay (bağlantı bilgisi, hata metni,
   dosya yolu) içermez.
3. **İlk açılışta veritabanı hazırlanır.** Geliştirme ortamında veritabanı hiç yokken uygulama
   başlatılırsa veritabanı kendiliğinden, şema değişiklik kayıtlarından (migration) oluşturulur;
   kimse elle bir şey çalıştırmaz.
4. **Tek doğrulama komutu.** `./scripts/check` (full) biçim, derleme, birim, bileşen ve entegrasyon
   testlerini ve bilinen açıklı paket taramasını çalıştırır; `--fast` bunların hızlı alt kümesidir
   (`docs/testing.md`, Two speeds). CI her push ve pull request'te full profili çalıştırır.
5. **Kurallar araçla zorlanır.** `docs/architecture.md`'deki yasak proje bağımlılıkları (1–3),
   `docs/conventions.md`'deki yasak saat API'leri ve uyarıların hata sayılması ilk günden etkindir:
   ihlal derlemeyi veya check'i kırmızı yapar.
6. **Arayüz Türkçe ve kültürü sabit.** Arayüz metinleri Türkçedir; uygulama kültürü tarayıcıdan
   bağımsız olarak `tr-TR`'dir.

## User experience
- **Flow:** Kullanıcı uygulamanın adresini açar → ana sayfa "LeaveManager" başlığıyla yüklenir →
  "Sistem durumu" bölümü kendiliğinden sunucuya sorar → sonucu gösterir. Kullanıcının yapacağı
  başka bir şey yoktur; yeniden denemek için sayfayı yeniler.
- **States (Sistem durumu bölümü):**
  - *Yükleniyor:* "Sistem durumu kontrol ediliyor…"
  - *Başarı:* "Sistem çalışıyor — veritabanı erişilebilir." ve uygulamanın sürüm numarası (ör. `0.1.0`).
  - *Veritabanı erişilemiyor:* "Sunucu çalışıyor ancak veritabanına erişilemiyor."
  - *Hata (sunucuya ulaşılamıyor, 10 saniye içinde yanıt yok veya beklenmeyen yanıt):* "Sunucuya ulaşılamadı. Lütfen daha
    sonra tekrar deneyin." — ham yanıt gösterilmez.
  - *Boş / yetkisiz:* yok — bölüm her zaman yukarıdaki dört durumdan birindedir; oturum yoktur.
- **Design reference:** none — the flow above is the design. Görsel cila yok; varsayılan şablon
  stili yeterli.
- **Accessibility:** Durum metni ekran okuyucuya duyurulan bir canlı bölgededir (`role="status"`);
  sayfanın tek bir ana başlığı vardır; durum yalnızca renkle değil metinle de anlatılır.

## Constraints & out of scope
- Sensitive area: none — kimlik ve yetki bu spec'te yoktur. Sistem durumu kimlik doğrulaması
  olmadan erişilen tek davranıştır ve kişi/kayıt verisi taşımaz. Oturum açma, demo kullanıcıları,
  `FallbackPolicy = RequireAuthenticatedUser` ve BR-5, oturumu getiren spec'e aittir; o spec sistem
  durumunu açıkça anonim işaretler.
- Kapsam dışı: izin talebi, onay/ret, bakiye, iş günü hesabı ve tüm iş kuralları (BR-1…BR-9);
  domain entity'leri (yalnızca boş proje iskeleti); e-posta, raporlama; e2e testi (bütçe 0,
  `docs/testing.md`); üretim dağıtımı (yalnızca yerel çalıştırma ve CI).
- Yalnızca .NET 10 SDK gerekir: Docker, Node veya ayrı bir veritabanı sunucusu yok.
- check kaynak bırakmaz: residue testi fast ve full profilde temiz (`docs/testing.md`, Resource
  hygiene) — BUILD'in Done koşuludur, kabul kriteri değildir.
- Split: önerilmedi — tek kullanıcı yeteneği (sistem durumunu görmek) ve 8 kriter.

## Acceptance criteria
- [ ] AC-1 — Veritabanı erişilebilirken sistem durumu sorgusu "çalışıyor, veritabanı erişilebilir"
  ve uygulamanın sürüm numarasını (ör. `0.1.0`) döndürür; oturum açmadan erişilir.
- [ ] AC-2 — Veritabanına erişilemediğinde sistem durumu sorgusu "veritabanı erişilemiyor" döndürür;
  yanıt hata metni, bağlantı bilgisi, dosya yolu veya iç tip adı içermez.
- [ ] AC-3 — Ana sayfa, sunucu yanıtı gelene kadar "Sistem durumu kontrol ediliyor…" metnini
  `role="status"` bölgesinde gösterir.
- [ ] AC-4 — Sunucu "çalışıyor, veritabanı erişilebilir" dediğinde ana sayfa "Sistem çalışıyor —
  veritabanı erişilebilir." ve uygulamanın sürüm numarasını gösterir.
- [ ] AC-5 — Sunucu "veritabanı erişilemiyor" dediğinde ana sayfa "Sunucu çalışıyor ancak
  veritabanına erişilemiyor." gösterir.
- [ ] AC-6 — Sunucuya ulaşılamadığında, 10 saniye içinde yanıt gelmediğinde veya beklenmeyen bir
  yanıt geldiğinde ana sayfa "Sunucuya
  ulaşılamadı. Lütfen daha sonra tekrar deneyin." gösterir; ham yanıt metni görünmez.
- [ ] AC-7 — Geliştirme ortamında veritabanı dosyası yokken başlatılan uygulama veritabanını
  migration'lardan oluşturur ve sistem durumu "veritabanı erişilebilir" der.
- [ ] AC-8 — Yalnızca .NET 10 SDK kurulu temiz bir klonda `./scripts/check` (full) yeşildir ve şu
  ihlallerin her biri check'i kırmızı yapar: `Domain`'den başka bir projeye referans, `Web`'den
  `Domain`'e veya `Api`'ye referans, `DateTime.Now`/`UtcNow`/`Today` veya `DateTimeOffset.Now`/
  `UtcNow` kullanımı, derleme uyarısı, biçim ihlali.

## Definition of Done
- [ ] Every acceptance criterion mapped to proof (test or reproducible observation)
- [ ] `scripts/check` green
- [ ] Independent review done; real findings fixed, noise rejected with written rationale, deferred ones in `specs/backlog.md`
- [ ] Docs / ADRs updated if behavior or architecture changed
- [ ] Spec moved to `specs/done/` (it becomes immutable there)

## Scorecard (fill at ship — honest numbers make the process improvable)
| Metric | Value |
|---|---|
| Spec revisions | |
| Fix rounds | |
| Review findings: real / noise / deferred | |
| Regressions introduced | |
| Bugs escaped to production | |
