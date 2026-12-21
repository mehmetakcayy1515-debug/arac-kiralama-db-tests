# 📽️ Sunum Notları – Araç Kiralama Çakışma Testi & Masaüstü Uygulaması

Bu dosya, `AracKiralamaUI` masaüstü uygulamasını ve `SQLQuery1.sql` çakışma testi betiğini bir sunumda/ödev tesliminde anlatmak için hazırlanmış slayt akışı ve konuşmacı notlarını içerir. Ekran görüntüleri `docs/screenshots/` klasöründedir.

---

## Slayt Akışı

### Slayt 1 – Kapak
**Başlık:** Araç Kiralama Veritabanı – Çakışma Kontrolü ve Görsel Yönetim Sistemi
**Alt başlık:** `AracKiralama14DB` · T-SQL · C# WinForms (.NET 10) · SQL Server
**Konuşmacı notu:** "Bu çalışmada araç kiralama veritabanımızı hem görsel bir masaüstü programına dönüştürdük hem de aynı aracın çakışan tarihlerde iki kez kiraya verilmesini engelleyen mekanizmayı test ediyoruz."

### Slayt 2 – Problem
- Aynı araç iki farklı müşteriye aynı tarihlerde kiralanırsa ne olur?
- Veritabanındaki 20+ nesneyi (tablo, görünüm, saklı yordam, tetikleyici) kullanmak için yalnızca SSMS'e mahkûm olmak.
**Konuşmacı notu:** "Kritik iş kuralı: bir araç, çakışan tarih aralığında yalnızca bir kez kirada olabilir. İkinci ihtiyaç ise bu kuralları görünür ve kullanılabilir hale getirmek."

### Slayt 3 – Çözüm Mimarisi
- **Veritabanı katmanı:** `dbo.sp_KiralamaEkle` kiralama eklemeden önce tarih çakışmasını kontrol eder; çakışma varsa `THROW 50002` fırlatır. Hata mesajı: *"Bu araç seçilen tarih aralığında zaten kirada veya rezerve."*
- **Uygulama katmanı:** `AracKiralamaUI` — C# WinForms, `Microsoft.Data.SqlClient`, tamamen kod ile kurulan Türkçe arayüz. Veritabanına şema/veri müdahalesi yoktur; mevcut tablo, görünüm, saklı yordam ve tetikleyicileri kullanır.
- **Test katmanı:** `SQLQuery1.sql` (SSMS) ve uygulamadaki **Çakışma Testi** sayfası aynı senaryoyu yürütür.

### Slayt 4 – Masaüstü Uygulaması: Genel Bakış
- Koyu kenar çubuğu, kart tabanlı içerik, üst çubuk ve durum çubuğu.
- 9 sayfa: Genel Bakış, Araçlar, Kiralamalar, Rezervasyonlar, Müşteriler, Ödemeler, Bakım, Raporlar, Çakışma Testi.
- Genel Bakış: KPI kartları (`sp_KpiOzetGetir`), filo durum panosu, operasyon radarı, şube performansı, ödeme tipi özeti.
- **Görsel:** `docs/screenshots/genel-bakis.png`
**Konuşmacı notu:** "Program açıldığında doğrudan veritabanının canlı özetiyle karşılaşıyoruz: 15 araç, 14 müsait, 79.835,00 ₺ toplam ciro."

### Slayt 5 – Sayfalar Turu
| Sayfa | Öne çıkan işlev | Veritabanı nesneleri |
| --- | --- | --- |
| Araçlar | Arama, segment filtreleri, özet görünümler, bakıma al / çıkar | `sp_AracListele`, `sp_AracBakimDurumuDegistir`, 3 görünüm, `AracDurumLoglari` |
| Kiralamalar | Durum filtreleri, yeni kiralama formu, süre uzatma, tamamlama | `sp_KiralamaListele`, `sp_KiralamaEkle`, `sp_KiralamaUzati`, `sp_KiralamaTamamla` |
| Rezervasyonlar | Oluşturma (canlı tutar tahmini), kiralamaya çevirme, iptal | `sp_RezervasyonOlustur`, `sp_RezervasyonuKiralamayaCevir`, `sp_RezervasyonIptalEt` |
| Müşteriler | Arama + ekle / güncelle / sil | `sp_MusteriEkle`, `sp_MusteriGuncelle`, `sp_MusteriSil` |
| Ödemeler | Tahsilat, ciro ve ödeme tipi özetleri | `sp_OdemeAl`, `vw_CiroOzeti`, `vw_OdemeTipiOzeti` |
| Bakım | Kayıt ekleme (tetikleyici aracı bakıma alır), tamamlama, özetler | `trg_Bakim_AfterInsert`, `sp_BakimTamamla`, `vw_AracPerformansOzeti` |
| Raporlar | 7 `sp_RaporGetir` raporu + 8 görünüm, çalışan SQL ekranda | `sp_RaporGetir`, 8 görünüm |
| Çakışma Testi | `SQLQuery1.sql`'in görsel hali | `sp_KiralamaEkle` |
- **Görseller:** `kiralamalar.png`, `araclar.png`, `bakim.png`, `raporlar.png`

### Slayt 6 – Test Stratejisi
| # | Adım | Amaç |
| :-: | --- | --- |
| 1 | Bütünlük kontrolü | Mevcut veride çakışan aktif kiralama var mı? |
| 2 | Referans kaydı | Test için güncel bir aktif kiralama seç |
| 3 | Çakışma testi | Aynı araç + aynı tarih aralığı + farklı müşteri ile eklemeyi dene |

### Slayt 7 – Canlı Demo
**A) Uygulamada (önerilen):**
1. `AracKiralamaUI` klasöründe `dotnet run` ile uygulamayı başlat.
2. Kenar çubuğundan **🧪 Çakışma Testi** sayfasına geç.
3. **▶ Testi Çalıştır** butonuna bas.
4. Adım kartlarının yeşile dönmesini ve konsol çıktısını göster:
   ```
   ✓ BAŞARILI! Engellenen Hata Kodu: 50002 | Mesaj: Bu araç seçilen tarih aralığında zaten kirada veya rezerve.
   ```
- **Görsel:** `docs/screenshots/cakisma-testi.png`

**B) SSMS'te (alternatif):**
1. `AracKiralama14DB` veritabanına bağlan, `SQLQuery1.sql` dosyasını aç.
2. **F5** ile çalıştır, Messages sekmesindeki aynı `BAŞARILI!` satırını göster.

### Slayt 8 – Sonuçlar
- ✅ Adım 1: Mevcut veride 1 araçta (Araç #1 – 15 AB 123) üst üste binen 3 `Aktif` kayıt var → uyarı olarak gösterilir; bu bir veri bütünlüğü bulgusudur.
- ✅ Adım 2: Referans kiralama kaydı (#87 · 21.12.2026 → 23.12.2026) listelendi.
- ✅ Adım 3: Çakışan kiralama **50002** hatası ile reddedildi; test kaydı istemci işlemi geri alınarak (rollback) veritabanına hiç yazılmadı.
- ✅ Test tekrar tekrar çalıştırılabilir; veritabanında kalıcı değişiklik oluşmaz.

### Slayt 9 – Teknik Detaylar
- **Katmanlar:** `Db.cs` (Query / Sp / Exec / ExecSql), `PageBase` (ortak düzen + `Run(...)` hata yakalama), `Theme` + `Ui` (tasarım sistemi), `Pages/*` (9 sayfa).
- **WinForms · `net10.0-windows`:** Tüm arayüz kod ile kurulur; `Microsoft.Data.SqlClient` 7.1.2; sabit piksel yerleşimi için `DpiUnaware` + Windows ölçeklemesi.
- **Hata yönetimi:** SQL 547 → *Kısıt İhlali (Veritabanı Kuralı)*, 2627/2601 → *Tekrarlanan Kayıt*, `THROW 500xx` → yordamın mesajı.
- **Güvenlik:** Parametreli komutlar; çakışma testi `BeginTransaction` + `finally { Rollback }`; başarı ölçütü `SqlException.Number == 50002`.
- **Test:** `SQLQuery1.sql`'de `TRY / CATCH` + `ERROR_NUMBER()` + `PRINT`; uygulamada aynı adımların görsel konsolu.

### Slayt 10 – Veritabanının Dürüst Aynası: Bulgular
Uygulama veritabanına müdahale etmez; mevcut nesnelerdeki durum literali tutarsızlıklarını (Türkçe `ı` / ASCII `i`) hata mesajı olarak gösterir. Ayrıntılar README'deki *Bilinen Veritabanı Davranışları* tablosundadır.
- `sp_KiralamaTamamla` → `N'Tamamlandı'` yazar, CHECK kısıtı `'Tamamlandi'` bekler → **547 kısıt ihlali**.
- `sp_AracBakimDurumuDegistir` → `NOT IN (N'Tamamlandı', N'İptal')` nedeniyle `'Tamamlandi'` kayıtları aktif sayılır → **50061**.
- `sp_RezervasyonuKiralamayaCevir` → `sp_KiralamaOlustur` içindeki çakışma kontrolleri (50043 / 50044) nedeniyle dönüştürme tamamlanamaz.
- `sp_KpiOzetGetir` / `vw_SubePerformans` → aynı literal sorunu: "Aktif Kiralama" 80, "Tamamlanan Ciro" 0,00 görünür.
**Konuşmacı notu:** "Bu bulguları uygulamada gizlemedik; arayüz veritabanının döndürdüğünü olduğu gibi gösteriyor ve düzeltme önerilerini README'de listeliyoruz."

### Slayt 11 – Sonuç & Kazanımlar
- İş kuralı veritabanı katmanında (`sp_KiralamaEkle`) garanti altında; test tekrarlanabilir ve veri değiştirmez.
- Veritabanı gerçek bir masaüstü uygulamasına dönüştü: 9 sayfa, 20+ nesne, Türkçe ve sunuma hazır arayüz.
- Bulunan veritabanı hataları belgelendi; düzeltmeler tek dosyada (SP + kısıt) uygulanabilir.

---

## Olası Sorular ve Kısa Cevaplar

**S: Test neden gerçekten çakışan bir kayıt oluşturmuyor?**
C: Çakışma tespit edilince saklı yordam hata fırlatır; uygulamada ayrıca dış işlem (transaction) her durumda geri alınır. SQL betiğinde de `CATCH` bloğu yalnızca mesajı yazdırır.

**S: `Hata 50002` ne anlama geliyor?**
C: Uygulama tarafından tanımlanmış özel hata kodu; çakışma durumunu ifade eder.

**S: Test neden mevcut veriye bağımlı?**
C: Gerçek bir aktif kiralama kaydının araç ve tarih bilgilerini referans alarak çakışma senaryosunu birebir tekrar üretir.

**S: Test başarısız olursa ne yapılmalı?**
C: `sp_KiralamaEkle` içindeki çakışma kontrolü (tarih aralığı + durum filtresi) gözden geçirilmelidir.

**S: Uygulama neden "Tamamla" / "Bakıma Al" işlemlerinde hata veriyor?**
C: Hata uygulamadan değil, veritabanındaki saklı yordamların `Tamamlandı` (Türkçe ı) yazmasından; CHECK kısıtı ve diğer yordamlar `Tamamlandi` (ASCII i) bekliyor. README'deki düzeltme önerileri uygulanınca bu işlemler de çalışır.

**S: Uygulama veritabanını değiştiriyor mu?**
C: Yalnızca kullanıcının açıkça başlattığı işlemler (yeni kiralama, ödeme, müşteri CRUD vb.) mevcut saklı yordamlar üzerinden yazma yapar. Çakışma Testi hiçbir kalıcı değişiklik bırakmaz.

**S: Başka bir bilgisayarda nasıl çalıştırılır?**
C: .NET 10 SDK + `AracKiralama14DB` kurulu SQL Server yeterli; `cd AracKiralamaUI; dotnet run`. Farklı sunucu için `ARAC_CONNSTR` ortam değişkeni kullanılır.

---

## Sunum Öncesi Kontrol Listesi

- [ ] `AracKiralama14DB` veritabanı erişilebilir durumda
- [ ] `Kiralamalar` tablosunda en az bir `Aktif` kayıt mevcut
- [ ] Uygulama bir kez açılıp tüm sayfalar gezildi (`dotnet run`)
- [ ] **Çakışma Testi** sayfasında *Testi Çalıştır* denendi
- [ ] SSMS açık ve `SQLQuery1.sql` yüklü (yedek demo için)
- [ ] `docs/screenshots/` görselleri slaytlara eklendi
