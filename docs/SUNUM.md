# 📽️ Sunum Notları – Araç Kiralama Çakışma Testi & Masaüstü Uygulaması

Bu dosya, `AracKiralamaUI` masaüstü uygulamasını, `SQLQuery1.sql` çakışma testi betiğini ve `SQL_Duzeltmeler.sql` veritabanı tutarlılık düzeltmelerini bir sunumda/ödev tesliminde anlatmak için hazırlanmış slayt akışı ve konuşmacı notlarını içerir. Ekran görüntüleri `docs/screenshots/` klasöründe, kapak tasarım görseli `docs/arayuz-tasarimi.png` dosyasındadır; bu görsel HTML değil, `AracKiralamaTasarim` adlı C# WinForms (GDI+) projesiyle canlı veritabanı verisinden çizilerek üretilir.

---

## Slayt Akışı

### Slayt 1 – Kapak
**Başlık:** Araç Kiralama Veritabanı – Çakışma Kontrolü, Veritabanı Tutarlılığı ve Görsel Yönetim Sistemi
**Alt başlık:** `AracKiralama14DB` · T-SQL · C# WinForms (.NET 10) · SQL Server
**Görsel:** `docs/arayuz-tasarimi.png` (3840×2160) — güncel Araçlar sayfası + sağda **YENİ** Veritabanı Tutarlılığı paneli (12 saklı yordam, 3 tetikleyici, 2 görünüm, 3 CHECK kısıtı). Görsel, `AracKiralamaTasarim` C# WinForms (GDI+) projesiyle canlı `AracKiralama14DB` verisinden çizilerek üretilmiştir.
**Konuşmacı notu:** "Bu çalışmada araç kiralama veritabanımızı hem görsel bir masaüstü programına dönüştürdük hem de çakışma kontrolünü test ettik. Ayrıca veritabanındaki durum literali tutarsızlıklarını, çakışma mantığı hatalarını ve tutarsız veriyi tek bir betikle düzelttik."

### Slayt 2 – Problem
- Aynı araç iki farklı müşteriye aynı tarihlerde kiralanırsa ne olur?
- Veritabanındaki 20+ nesneyi (tablo, görünüm, saklı yordam, tetikleyici) kullanmak için yalnızca SSMS'e mahkûm olmak.
- Eski veride üst üste binen aktif kiralamalar ve birbirini tutmayan durum literalleri (`Tamamlandi` / `Tamamlandı`, `Bakimda` / `Bakımda`) nedeniyle bazı yordamlar hata veriyordu.
**Konuşmacı notu:** "Kritik iş kuralı: bir araç, çakışan tarih aralığında yalnızca bir kez kirada olabilir. İkinci ihtiyaç ise bu kuralları görünür, tutarlı ve kullanılabilir hale getirmek."

### Slayt 3 – Çözüm Mimarisi
- **Veritabanı katmanı:** `dbo.sp_KiralamaEkle` kiralama eklemeden önce tarih çakışmasını kontrol eder; çakışma varsa `THROW 50002` fırlatır. Hata mesajı: *"Bu araç seçilen tarih aralığında zaten kirada veya rezerve."* Ortak kural: yarı açık aralık `[Başlangıç, Bitiş)` ve yalnızca aktif kayıtlar (`Aktif` kiralama; `Beklemede`/`Onaylandı` rezervasyon).
- **Tutarlılık katmanı:** `SQL_Duzeltmeler.sql` — kanonik Türkçe durum değerleri, CHECK kısıtları, 12 saklı yordam, 3 tetikleyici, 2 görünüm ve veri temizliği tek bir idempotent betikle uygulandı.
- **Uygulama katmanı:** `AracKiralamaUI` — C# WinForms, `Microsoft.Data.SqlClient`, tamamen kod ile kurulan Türkçe arayüz. Şema oluşturmaz/değiştirmez; mevcut tablo, görünüm, saklı yordam ve tetikleyicileri kullanır.
- **Test katmanı:** `SQLQuery1.sql` (SSMS) ve uygulamadaki **Çakışma Testi** sayfası aynı senaryoyu yürütür.

### Slayt 4 – Masaüstü Uygulaması: Genel Bakış
- Koyu kenar çubuğu, kart tabanlı içerik, üst çubuk ve durum çubuğu.
- 9 sayfa: Genel Bakış, Araçlar, Kiralamalar, Rezervasyonlar, Müşteriler, Ödemeler, Bakım, Raporlar, Çakışma Testi.
- Genel Bakış: KPI kartları (`sp_KpiOzetGetir`), filo durum panosu, operasyon radarı, şube performansı, ödeme tipi özeti.
- **Görsel:** `docs/screenshots/genel-bakis.png`
**Konuşmacı notu:** "Program açıldığında doğrudan veritabanının canlı özetiyle karşılaşıyoruz: 15 araç, 13 müsait, 2 aktif kiralama, 0 bekleyen rezervasyon ve 96.380,00 ₺ toplam ciro. KPI'lar artık gerçek ve tutarlı veriden hesaplanıyor."

### Slayt 5 – Sayfalar Turu
| Sayfa | Öne çıkan işlev | Veritabanı nesneleri |
| --- | --- | --- |
| Araçlar | Arama, segment filtreleri, özet görünümler, bakıma al / çıkar | `sp_AracListele`, `sp_AracBakimDurumuDegistir`, 3 görünüm, `AracDurumLoglari` |
| Kiralamalar | Durum filtreleri (DB'den dinamik), yeni kiralama formu, süre uzatma, tamamlama | `sp_KiralamaListele`, `sp_KiralamaEkle`, `sp_KiralamaUzati`, `sp_KiralamaTamamla` |
| Rezervasyonlar | Oluşturma (canlı tutar tahmini), kiralamaya çevirme, iptal | `sp_RezervasyonOlustur`, `sp_RezervasyonuKiralamayaCevir`, `sp_RezervasyonIptalEt` |
| Müşteriler | Arama + ekle / güncelle / sil | `sp_MusteriEkle`, `sp_MusteriGuncelle`, `sp_MusteriSil` |
| Ödemeler | Tahsilat, ciro ve ödeme tipi özetleri | `sp_OdemeAl`, `vw_CiroOzeti`, `vw_OdemeTipiOzeti` |
| Bakım | Kayıt ekleme (tetikleyici aracı bakıma alır), tamamlama, özetler; tamamlananlar yeşil **✔ Evet** | `trg_Bakim_AfterInsert`, `sp_BakimTamamla`, `vw_AracPerformansOzeti` |
| Raporlar | 7 `sp_RaporGetir` raporu + 8 görünüm, çalışan SQL ekranda | `sp_RaporGetir`, 8 görünüm |
| Çakışma Testi | `SQLQuery1.sql`'in görsel hali | `sp_KiralamaEkle` |
- **Görseller:** `kiralamalar.png`, `araclar.png`, `bakim.png`, `raporlar.png`, `arayuz-tasarimi.png`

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
- ✅ Adım 1: Aynı araçta birden fazla `Aktif` kiralama **yok** → sonuç boş (0 satır).
- ✅ Adım 2: Referans kiralama kaydı (#89 · Araç #11 – 06AUD604 · 22.12.2026 → 25.12.2026) listelendi.
- ✅ Adım 3: Çakışan kiralama **50002** hatası ile reddedildi; test kaydı istemci işlemi geri alınarak (rollback) veritabanına hiç yazılmadı.
- ✅ Test tekrar tekrar çalıştırılabilir; veritabanında kalıcı değişiklik oluşmaz.

### Slayt 9 – Teknik Detaylar
- **Katmanlar:** `Db.cs` (Query / Sp / Exec / ExecSql), `PageBase` (ortak düzen + `Run(...)` hata yakalama), `Theme` + `Ui` (tasarım sistemi), `Pages/*` (9 sayfa).
- **WinForms · `net10.0-windows`:** Tüm arayüz kod ile kurulur; `Microsoft.Data.SqlClient` 7.1.2; sabit piksel yerleşimi için `DpiUnaware` + Windows ölçeklemesi.
- **Hata yönetimi:** SQL 547 → *Kısıt İhlali (Veritabanı Kuralı)*, 2627/2601 → *Tekrarlanan Kayıt*, `THROW 500xx` → yordamın mesajı.
- **Güvenlik:** Parametreli komutlar; çakışma testi `BeginTransaction` + `finally { Rollback }`; başarı ölçütü `SqlException.Number == 50002`.
- **Görsel üretici (`AracKiralamaTasarim`):** Kapak görselini çizen ayrı bir C# WinForms (GDI+) projesi; `PosterRenderer.cs` 1920×1080 tuvali çizer, `Draw.cs` şekil/gradyan/gölge/vektör ikon yardımcılarını sağlar, `PosterData.cs` verileri canlı DB'den okur. Proje normal çalıştırıldığında (`F5` / `dotnet run`) poster değil, `AracKiralamaUI` projesindeki gerçek ve etkileşimli uygulama (9 sayfa, tüm düğmeler aktif) açılır; `--tasarim` poster önizlemesini (`TasarimForm.cs` — **PNG Kaydet** / **Canlı Uygulamayı Aç** / **Yenile**) açar, `--export` ile 3840×2160 PNG üretir. HTML/CSS kullanılmaz.
- **Test:** `SQLQuery1.sql`'de `TRY / CATCH` + `ERROR_NUMBER()` + `PRINT`; uygulamada aynı adımların görsel konsolu. Düzeltmeler ayrıca rollback'li otomatik testlerle doğrulandı.

### Slayt 10 – Veritabanı Tutarlılığı: Yapılan Düzeltmeler
`SQL_Duzeltmeler.sql` tek betikle uygulandı (idempotent); ayrıntılar README'deki *Veritabanı Tutarlılığı ve Yapılan Düzeltmeler* bölümündedir.
- **Kanonik durumlar + CHECK kısıtları:** `Kiralamalar` (`Aktif` / `Tamamlandı` / `İptal`), `Araclar` (`Müsait` / `Kirada` / `Bakımda`), `Rezervasyonlar` (`Beklemede` / `Onaylandı` / `İptal` / `Kiralamaya Dönüştü`); eski ASCII veriler ve `AracDurumLoglari` normalize edildi.
- **Çakışma kuralı:** `[Başlangıç, Bitiş)` yarı açık aralık + yalnızca aktif kayıtlar; `Bitis > Baslangic` zorunluluğu (`50001` / `50020` / `50040`); `sp_KiralamaOlustur` dönüştürülen rezervasyonu `@RezervasyonID` ile hariç tutar.
- **Yordam ve tetikleyici düzeltmeleri:** `sp_KiralamaTamamla`, `sp_AracBakimDurumuDegistir`, `sp_RezervasyonuKiralamayaCevir`, `sp_KiralamaUzati`, `sp_KiralamaEkle`, `trg_Bakim_AfterInsert` / `AfterUpdate`, `trg_Kiralamalar_AfterInsert`; `vw_SubeAracOzeti` ve `vw_SubePerformans` yenilendi.
- **Veri temizliği:** Araç #1'de üst üste binen aktif kayıtlardan #87 bırakıldı, #2 ve #6 iptal edildi; ödeme ve ek hizmet #87'ye bağlandı (3.000,00 ₺, `KrediKarti`); 31/31 bakım kaydı tamamlandı.
- **Raporlar:** `sp_Rapor_EnCokKiralayanMusteriler` içindeki sabit `68543` kaldırıldı, harcama `ToplamTutar` üzerinden hesaplanıyor; `sp_KpiOzetGetir` → 2 aktif kiralama, 0 bekleyen rezervasyon, 96.380,00 ₺ toplam ciro.
**Konuşmacı notu:** "Bulguları belgelemekle kalmadık; tek bir tekrar çalıştırılabilir betikle veritabanını tutarlı hale getirdik ve ardından tüm akışları rollback'li testlerle doğruladık."

### Slayt 11 – Sonuç & Kazanımlar
- İş kuralı veritabanı katmanında (`sp_KiralamaEkle`) garanti altında; test tekrarlanabilir ve veri değiştirmez.
- Veritabanı gerçek bir masaüstü uygulamasına dönüştü: 9 sayfa, 20+ nesne, Türkçe ve sunuma hazır arayüz.
- Tutarlılık düzeltmeleri tek dosyada (`SQL_Duzeltmeler.sql`): 12 saklı yordam, 3 tetikleyici, 2 görünüm, 3 CHECK kısıtı ve temiz veri.
- Sunum kapağı için güncel tasarım görseli (`docs/arayuz-tasarimi.png`) — sağdaki **YENİ** Veritabanı Tutarlılığı paneliyle; görsel C# WinForms (GDI+) projesi `AracKiralamaTasarim` ile canlı veriden çizildi.

---

## Olası Sorular ve Kısa Cevaplar

**S: Test neden gerçekten çakışan bir kayıt oluşturmuyor?**
C: Çakışma tespit edilince saklı yordam hata fırlatır; uygulamada ayrıca dış işlem (transaction) her durumda geri alınır. SQL betiğinde de `CATCH` bloğu yalnızca mesajı yazdırır.

**S: `Hata 50002` ne anlama geliyor?**
C: Uygulama tarafından tanımlanmış özel hata kodu; çakışma durumunu ifade eder.

**S: Test neden mevcut veriye bağımlı?**
C: Gerçek bir aktif kiralama kaydının araç ve tarih bilgilerini referans alarak çakışma senaryosunu birebir tekrar üretir.

**S: Aynı gün iade edilen araç aynı gün yeniden kiralanabilir mi?**
C: Evet. Aralıklar yarı açık `[Başlangıç, Bitiş)` olarak karşılaştırılır (`@Bas < k.Bitis AND @Bit > k.Baslangic`); bitiş günü yeni kiralamanın başlangıcı olabilir.

**S: Test başarısız olursa ne yapılmalı?**
C: `sp_KiralamaEkle` içindeki çakışma kontrolü (yarı açık tarih aralığı + `ISNULL(Durum, N'Aktif') = N'Aktif` filtresi) gözden geçirilmelidir.

**S: Önceden "Tamamla" / "Bakıma Al" işlemleri neden hata veriyordu, şimdi çalışıyor mu?**
C: Eski sorun, saklı yordamların `N'Tamamlandı'` / `N'Bakımda'` yazması, CHECK kısıtı ve diğer nesnelerin ASCII `Tamamlandi` / `Bakimda` beklemesiydi. `SQL_Duzeltmeler.sql` tüm literalleri kanonik Türkçe değerlere taşıdı, kısıtları yeniledi ve akışlar rollback'li testlerle doğrulandı; artık tamamlama, bakım, rezervasyon dönüştürme ve süre uzatma sorunsuz çalışıyor.

**S: Uygulama veritabanını değiştiriyor mu?**
C: Uygulama şema oluşturmaz/değiştirmez; yalnızca kullanıcının açıkça başlattığı işlemler (yeni kiralama, ödeme, müşteri CRUD vb.) mevcut saklı yordamlar üzerinden yazma yapar. Şema/veri tutarlılık düzeltmeleri ayrı bir geçiş betiği olan `SQL_Duzeltmeler.sql` ile bir kez uygulanır. Çakışma Testi hiçbir kalıcı değişiklik bırakmaz.

**S: Başka bir bilgisayarda nasıl çalıştırılır?**
C: .NET 10 SDK + `AracKiralama14DB` kurulu SQL Server yeterli; `SQL_Duzeltmeler.sql` bir kez çalıştırılır, ardından `cd AracKiralamaUI; dotnet run`. Farklı sunucu için `ARAC_CONNSTR` ortam değişkeni kullanılır.

---

## Sunum Öncesi Kontrol Listesi

- [ ] `AracKiralama14DB` veritabanı erişilebilir durumda
- [ ] `SQL_Duzeltmeler.sql` uygulanmış (kanonik durumlar, kısıtlar, güncel yordamlar)
- [ ] `Kiralamalar` tablosunda en az bir `Aktif` kayıt mevcut
- [ ] Uygulama bir kez açılıp tüm sayfalar gezildi (`dotnet run`)
- [ ] **Çakışma Testi** sayfasında *Testi Çalıştır* denendi
- [ ] SSMS açık ve `SQLQuery1.sql` yüklü (yedek demo için)
- [ ] `docs/screenshots/` görselleri ve `docs/arayuz-tasarimi.png` slaytlara eklendi
