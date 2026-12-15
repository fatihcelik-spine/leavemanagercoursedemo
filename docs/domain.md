# Domain

> Bootstrap kararlarıdır (2026-12-15). İş, insanlar ve agent'lar arasındaki ortak dil. Burada olmayan
> bir terim için agent kendi anlamını uydurur — terimi önce buraya ekleyin.

## Ubiquitous language

| Term | Meaning | Notes / not to be confused with |
|---|---|---|
| Çalışan (`Employee`) | İzin talep eden kullanıcı. Tam olarak bir Yöneticiye bağlıdır. | Yönetici de bir Çalışandır; kendi talebi için kendi yöneticisine bağlıdır. |
| Yönetici (`Manager`) | Ekibindeki Çalışanların taleplerini onaylayan/reddeden kullanıcı. | Rol değil ilişkidir: "X'in yöneticisi" sorusu her zaman kayıtlı ilişkiden okunur. |
| İzin talebi (`LeaveRequest`) | Bir Çalışanın belirli bir tarih aralığı ve İzin türü için başvurusu. | Onaylanmış talep "izin"dir; ayrı bir kayıt yoktur. |
| İzin türü (`LeaveType`) | `Annual` (Yıllık), `Excuse` (Mazeret), `Sick` (Hastalık). | Bakiyeden yalnızca `Annual` düşer. |
| İzin bakiyesi (`LeaveBalance`) | Çalışanın içinde bulunulan takvim yılında kalan yıllık izin günü. | Saklanan bir sayı değil; hak − onaylanan − bekleyen yıllık günler olarak hesaplanır. |
| Yıllık hak (`AnnualEntitlement`) | Her takvim yılı başında verilen yıllık izin günü: **14**. | Devir yok (BR-8). |
| İş günü (`WorkingDay`) | Cumartesi veya Pazar olmayan gün. | Takvim günü değildir; resmi tatil MVP'de yoktur. |
| İzin süresi | Talebin başlangıç ve bitiş günleri **dahil** iş günü sayısı. | `DayNumber` farkı değildir (Known traps). |
| Durum (`LeaveStatus`) | `Pending` (Beklemede), `Approved` (Onaylandı), `Rejected` (Reddedildi), `Cancelled` (İptal). | Sonuçlanmış = `Approved`, `Rejected` veya `Cancelled`. |
| Ret gerekçesi (`RejectionReason`) | Yöneticinin reddederken yazdığı zorunlu açıklama. | Talepteki Çalışan açıklamasıyla karışmasın. |

## Business rules
- **BR-1:** İzin süresi iş günü olarak hesaplanır; Cumartesi ve Pazar sayılmaz. Resmi tatiller sayılır (MVP'de tatil takvimi yok).
- **BR-2:** Bitiş tarihi başlangıç tarihinden önce olamaz. Başlangıç = bitiş (tek günlük izin) geçerlidir. İzin süresi 0 iş günü olan talep (yalnızca hafta sonu) geçersizdir.
- **BR-3:** Yıllık izin talebinin süresi, Çalışanın o yılki bakiyesini (hak − onaylanan − bekleyen yıllık günler) aşamaz.
- **BR-4:** Bir Çalışanın `Pending` veya `Approved` durumundaki talepleri tarih olarak çakışamaz (bir gün ortak olması çakışmadır).
- **BR-5:** Bir talebi yalnızca talep sahibinin kayıtlı Yöneticisi onaylayabilir veya reddedebilir. Hiç kimse kendi talebini onaylayamaz veya reddedemez.
- **BR-6:** Reddetme boş olmayan bir Ret gerekçesi ister; onay gerekçe istemez.
- **BR-7:** Çalışan, başlangıç tarihi henüz gelmemiş `Pending` veya `Approved` talebini iptal edebilir. Onaylı yıllık izin iptal edilince günleri bakiyeye geri döner.
- **BR-8:** Yıllık bakiye her takvim yılı başında Yıllık hak (14 gün) ile başlar; önceki yıldan devir yoktur. Yıl sınırını aşan talep MVP'de reddedilir (başlangıç ve bitiş aynı yılda olmalı).
- **BR-9:** Başlangıç tarihi bugünden önce olan talep oluşturulamaz. "Bugün" sunucunun `TimeProvider`'ından alınır.

## Key domain invariants
- İzin bakiyesi hiçbir zaman negatif olamaz.
- Sonuçlanmış bir talep (`Approved`, `Rejected`, `Cancelled`) yeniden `Pending` olamaz. İzinli geçişler yalnızca:
  `Pending → Approved`, `Pending → Rejected`, `Pending → Cancelled`, `Approved → Cancelled`.
- Bir talebin tarihleri ve türü oluşturulduktan sonra değişmez (değişiklik = iptal + yeni talep).

## Sensitive areas
- **Kimlik ve yetki (identity & authorization):** kim kimin talebini görebilir, onaylayabilir, reddedebilir
  (BR-5) ve kim oturum açabilir. Bu alana dokunan bir spec Constraints'te `Sensitive area: Kimlik ve yetki` yazar.
- Kişisel/sağlık verisi (hastalık izni) gerçek bir üründe hassas olurdu; bu demoda yalnızca sahte veri
  kullanıldığı için hassas alan olarak işaretlenmedi (bootstrap kararı, 2026-12-15).
