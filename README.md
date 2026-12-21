# 🚗 Araç Kiralama Veritabanı – Çakışma Testleri & Masaüstü Uygulaması

![SQL Server](https://img.shields.io/badge/SQL%20Server-2016%2B-CC2927?logo=microsoftsqlserver&logoColor=white)
![T-SQL](https://img.shields.io/badge/Language-T--SQL-4479A1)
![.NET](https://img.shields.io/badge/.NET-10%20%C2%B7%20WinForms-512BD4)
![Test](https://img.shields.io/badge/Test-Çakışma%20Kontrolü-2EA043)
![Durum](https://img.shields.io/badge/Durum-Hazır-success)

`AracKiralama14DB` veritabanı üzerinde çalışan iki parçalı bir proje:

1. **`AracKiralamaUI`** – Veritabanını görsel bir masaüstü programına dönüştüren C# WinForms uygulaması (Türkçe arayüz, sunuma hazır).
2. **`SQLQuery1.sql`** – Aynı aracın aynı tarih aralığında iki kez kiraya verilmesini engelleyen `dbo.sp_KiralamaEkle` saklı yordamının doğru çalıştığını kanıtlayan T-SQL test betiği. Uygulamadaki **Çakışma Testi** sayfası bu betiğin görsel halidir.

> **Kısa özet:** Test, mevcut bir `Aktif` kiralamayla birebir çakışan yeni bir kiralama oluşturmaya çalışır. Sistem bunu **Hata 50002** ile reddederse çakışma kontrolü doğru çalışıyor demektir.

---

## 📸 Ekran Görüntüleri

Gerçek `AracKiralama14DB` verisiyle alınmıştır (1400×860).

| Genel Bakış | Kiralamalar |
| --- | --- |
| ![Genel Bakış](docs/screenshots/genel-bakis.png) | ![Kiralamalar](docs/screenshots/kiralamalar.png) |

| Araçlar | Bakım |
| --- | --- |
| ![Araçlar](docs/screenshots/araclar.png) | ![Bakım](docs/screenshots/bakim.png) |

| Raporlar | Çakışma Testi |
| --- | --- |
| ![Raporlar](docs/screenshots/raporlar.png) | ![Çakışma Testi](docs/screenshots/cakisma-testi.png) |

| Rezervasyonlar | Ödemeler | Müşteriler |
| --- | --- | --- |
| ![Rezervasyonlar](docs/screenshots/rezervasyonlar.png) | ![Ödemeler](docs/screenshots/odemeler.png) | ![Müşteriler](docs/screenshots/musteriler.png) |

---

## 🖥️ Masaüstü Uygulaması (`AracKiralamaUI`)

Veritabanındaki tabloları, görünümleri, saklı yordamları ve tetikleyicileri tek bir modern arayüzden kullanılabilir hale getirir. Uygulama **veritabanına şema veya veri müdahalesi yapmaz**; tüm işlemler mevcut saklı yordamlar ve parametreli sorgularla yürütülür.

### Sayfalar

| Sayfa | Neler yapılabilir? | Kullanılan veritabanı nesneleri |
| --- | --- | --- |
| **📊 Genel Bakış** | KPI kartları (toplam/müsait araç, aktif kiralama, bekleyen rezervasyon, toplam ciro); filo durum panosu, operasyon radarı (ilk 8 risk), şube performansı, ödeme tipi özeti | `sp_KpiOzetGetir`, `vw_FiloDurumPanosu`, `vw_OperasyonRadar`, `vw_SubePerformans`, `vw_OdemeTipiOzeti` |
| **🚗 Araçlar** | Plaka/durum arama (`sp_AracListele`), "Sadece müsait" filtresi, segment sekmeleri (Ekonomik / Orta / Lüks), özet görünümler (Fiyat, Şube, Performans, Durum Logları), **Bakıma Al / Bakımdan Çıkar** | `Araclar`, `AracMarkalari`, `AracModelleri`, `AracDurumLoglari`, `sp_AracListele`, `sp_AracBakimDurumuDegistir`, `vw_AracFiyatOzeti`, `vw_SubeAracOzeti`, `vw_AracPerformansOzeti` |
| **📄 Kiralamalar** | Durum filtreleri (Tümü / Aktif / Tamamlandi), seçili kiralamayı **Tamamla**, **süre uzat**, çakışma kontrollü **Yeni Kiralama** formu (gün × ücret otomatik hesap) | `sp_KiralamaListele`, `sp_KiralamaEkle`, `sp_KiralamaUzati`, `sp_KiralamaTamamla`, `Kiralamalar`, `Araclar`, `Musteriler`, `Personel`, `Subeler` |
| **📅 Rezervasyonlar** | Rezervasyon oluşturma (canlı tahmini tutar), **Kiralamaya Çevir**, **İptal Et** | `sp_RezervasyonOlustur`, `sp_RezervasyonListele`, `sp_RezervasyonuKiralamayaCevir`, `sp_RezervasyonIptalEt`, `Rezervasyonlar` |
| **👥 Müşteriler** | Ad soyad / telefon / e-posta arama, ekleme, güncelleme (telefon + e-posta), silme | `sp_MusteriEkle`, `sp_MusteriGuncelle`, `sp_MusteriSil`, `Musteriler` |
| **💳 Ödemeler** | Tahsilat kaydı (**Ödeme Al**), tüm ödemeler, ciro özeti, ödeme tipi özeti | `sp_OdemeAl`, `Odemeler`, `vw_CiroOzeti`, `vw_OdemeTipiOzeti` |
| **🔧 Bakım** | Bakım kaydı ekleme (tetikleyici aracı bakıma alır), **Bakımı Tamamla**, performans ve şube özetleri | `BakimKayitlari`, `sp_BakimTamamla`, `trg_Bakim_AfterInsert`, `vw_AracPerformansOzeti`, `vw_SubeAracOzeti` |
| **📈 Raporlar** | 7 `sp_RaporGetir` raporu + 8 özet görünüm; her raporun çalıştırılan SQL'i ekranda gösterilir | `sp_RaporGetir`, `vw_FinansOzeti`, `vw_AylikGelirOzeti`, `vw_SubePerformans`, `vw_GecikmisKiralamalar`, `vw_GecikenKiralamalar`, `vw_MusaitAraclar`, `vw_KiralamaDetay`, `vw_SonSistemOzeti` |
| **🧪 Çakışma Testi** | `SQLQuery1.sql`'in görsel hali: 3 adımlık doğrulama, adım kartları, referans kayıt tablosu ve SSMS benzeri konsol çıktısı | `sp_KiralamaEkle`, `Kiralamalar`, `Musteriler` |

### ⚙️ Gereksinimler

- Windows 10 / 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (Windows Desktop bileşeni ile)
- SQL Server (LocalDB, Express, Developer veya standart sürüm) ve `AracKiralama14DB` veritabanı
- NuGet: `Microsoft.Data.SqlClient` 7.1.2 (proje ile birlikte otomatik geri yüklenir)

### 🚀 Çalıştırma

```powershell
cd AracKiralamaUI
dotnet run
```

Varsayılan bağlantı dizesi yerel SQL Server'a Windows kimlik doğrulamasıyla bağlanır:

```
Server=localhost;Database=AracKiralama14DB;Trusted_Connection=True;TrustServerCertificate=True;
```

Farklı bir sunucu / kullanıcı için `ARAC_CONNSTR` ortam değişkeni yeterlidir:

```powershell
$env:ARAC_CONNSTR = "Server=.\SQLEXPRESS;Database=AracKiralama14DB;Integrated Security=True;TrustServerCertificate=True;"
dotnet run
```

Tek dosyalık yayın çıktısı almak isterseniz:

```powershell
dotnet publish -c Release -r win-x64 --self-contained false
```

### ✨ Arayüz ve Teknik Notlar

- **C# WinForms · `net10.0-windows`** – Arayüz tamamen kod ile kurulur (tasarımcı dosyası yok), `Microsoft.Data.SqlClient` ile doğrudan SQL Server'a bağlanır.
- **Koyu kenar çubuğu + kart tabanlı içerik** – Her sayfa `PageBase` sınıfından türer; başlık, açıklama, araç çubuğu, grid ve sağ form düzeni ortak bileşenlerle kurulur. `PageBase.Run(...)` sorguları çalıştırır, hataları yakalar ve durum çubuğunu günceller.
- **Türkçe hata çevirisi** – SQL hataları kullanıcıya anlaşılır başlıklarla gösterilir: `547` → *Kısıt İhlali (Veritabanı Kuralı)*, `2627/2601` → *Tekrarlanan Kayıt*, `THROW 500xx` → saklı yordamın kendi mesajı.
- **Veriye sadık görünüm** – Veritabanındaki durum değerleri (`Aktif`, `Tamamlandi`, `Müsait`, `Kirada`) olduğu gibi korunur; yalnızca renklendirme için normalize edilir. Tarihler `dd.MM.yyyy`, tutarlar `1.234,56 ₺` biçimindedir.
- **Ölçekleme** – Sabit piksel yerleşimi için süreç DPI'dan bağımsız çalışır (`ApplicationHighDpiMode=DpiUnaware`); Windows, %125 gibi ölçeklemelerde pencereyi kendisi büyütür. Pencere açılışta ekranın çalışma alanına sığdırılır.
- **Güvenli işlemler** – Tüm parametreler `SqlParameter` ile geçirilir. Çakışma Testi Adım 3, `sp_KiralamaEkle`'yi istemci tarafında açılan bir işlem (`BeginTransaction`) içinde çağırır ve sonuç ne olursa olsun `Rollback` eder; yani yordam çakışmayı engellemese bile test kaydı veritabanında kalmaz.
- **Komut dışı doğrulama** – Çakışma Testi başarı ölçütü `SqlException.Number == 50002`'dir; diğer hatalar "beklenmeyen hata" olarak raporlanır.

### 📂 Proje Yapısı

```
arac-kiralama-db-tests/
├── README.md                     # Bu dosya
├── SQLQuery1.sql                 # Çakışma testi betiği (SSMS)
├── docs/
│   ├── SUNUM.md                  # Slayt akışı ve sunum notları
│   └── screenshots/              # Uygulama ekran görüntüleri
└── AracKiralamaUI/               # C# WinForms masaüstü uygulaması
    ├── AracKiralamaUI.csproj
    ├── Program.cs                # Giriş noktası
    ├── MainForm.cs               # Kenar çubuğu, üst çubuk, durum çubuğu, sayfa yönlendirme
    ├── Theme.cs                  # Renk ve yazı tipi paleti
    ├── Ui.cs                     # Ortak kontroller (buton, kart, grid, combo, alanlar)
    ├── Db.cs                     # SQL Server erişim katmanı (Query / Sp / Exec / ExecSql)
    ├── PageBase.cs               # Sayfa tabanı ve düzen yardımcıları
    └── Pages/
        ├── DashboardPage.cs      # Genel Bakış
        ├── AraclarPage.cs        # Araçlar
        ├── KiralamalarPage.cs    # Kiralamalar
        ├── RezervasyonlarPage.cs # Rezervasyonlar
        ├── MusterilerPage.cs     # Müşteriler
        ├── OdemelerPage.cs       # Ödemeler
        ├── BakimPage.cs          # Bakım
        ├── RaporlarPage.cs       # Raporlar
        └── CakismaTestiPage.cs   # Çakışma Testi
```

---

## 🧪 SQL Çakışma Testi (`SQLQuery1.sql`)

### 📌 Amaç

Araç kiralama sistemlerinde en kritik iş kuralı, aynı aracın çakışan tarihlerde birden fazla kez kiraya verilmemesidir. Bu proje, ilgili iş kuralının veritabanı katmanında gerçekten uygulandığını **tek betikle, tekrarlanabilir ve veri değiştirmeden** doğrular.

### 🧪 Test Senaryosu

| # | Adım | Ne Kontrol Edilir? | Beklenen Sonuç |
| :-: | --- | --- | --- |
| 1 | **Bütünlük Kontrolü** | Aynı araçta birden fazla `Aktif` kiralama var mı? | Boş sonuç kümesi |
| 2 | **Referans Kaydı** | Testte kullanılacak en güncel `Aktif` kiralama ve tarih aralığı | Tek satırlık kayıt |
| 3 | **Çakışma Testi** | Aynı araç + aynı tarih aralığı + farklı müşteri ile `sp_KiralamaEkle` çağrısı | **Hata 50002** – kiralama reddedilir |

### 🚀 Kullanım (SSMS)

1. Betiği **SQL Server Management Studio (SSMS)** veya **Azure Data Studio** ile açın.
2. Bağlantıyı `AracKiralama14DB` veritabanına yapın.
3. `SQLQuery1.sql` dosyasının tamamını çalıştırın (**F5**).
4. **Messages** sekmesindeki çıktıyı kontrol edin.

> Aynı testi grafik arayüzde yapmak için uygulamadaki **🧪 Çakışma Testi** sayfasında *Testi Çalıştır* butonuna basmanız yeterlidir.

### ✅ Beklenen Çıktı

**Messages:**

```
BAŞARILI! Engellenen Hata Kodu: 50002 | Mesaj: Bu araç seçilen tarih aralığında zaten kirada veya rezerve.
```

**Results (Adım 1):**

```
(0 rows affected)
```

**Results (Adım 2):**

| KiralamaID | AracID | MusteriID | BaslangicTarihi | BitisTarihi | Durum |
| :-: | :-: | :-: | --- | --- | :-: |
| 87 | 1 | 7 | 2026-12-21 | 2026-12-23 | Aktif |

> ❌ `BAŞARISIZ: Çakışan kiralama engellenmedi!` mesajı görülürse çakışma kontrolü çalışmıyor demektir.
> ℹ️ Adım 1'de mevcut veride çakışan aktif kayıt bulunduğu için uyarı satırı görülebilir (aşağıdaki *Bilinen veritabanı davranışları* bölümüne bakın); bu durum Adım 3'ün sonucunu değiştirmez.

### 🧠 Nasıl Çalışır?

- Betik, `Kiralamalar` tablosundan güncel bir `Aktif` kaydın **araç, başlangıç ve bitiş tarihlerini** değişkenlere alır.
- `sp_KiralamaEkle` saklı yordamı; aynı araç için farklı müşteriyle, aynı tarih aralığında çağrılır.
- Saklı yordamın fırlattığı hata `TRY / CATCH` bloğu ile yakalanır ve `ERROR_NUMBER()` ile ekrana yazdırılır.
- Hata alındığında işlem geri alındığı için **veritabanında kalıcı bir değişiklik oluşmaz**.

| Bileşen | Rolü |
| --- | --- |
| `sp_KiralamaEkle` | Kiralama ekleme + çakışma kontrolü |
| `TRY / CATCH` | Beklenen hatayı yakalayıp raporlama |
| `THROW 50002` (yordam içinde) | Çakışma durumunda özel hata kodu |

---

## ⚠️ Bilinen Veritabanı Davranışları

Aşağıdaki durumlar **mevcut veritabanı nesnelerinden ve veriden** kaynaklanır. Uygulama veritabanına müdahale etmez; bu durumlarda saklı yordamın döndürdüğü hatayı veya görünümün döndürdüğü değeri olduğu gibi gösterir. Sunumda "sistemin dürüst aynası" olarak anlatılabilir.

| # | Nesne | Gözlem | Kullanıcıya etkisi |
| :-: | --- | --- | --- |
| 1 | `sp_KiralamaTamamla` | `Durum = N'Tamamlandı'` (Türkçe **ı**) yazar; ancak `CK__Kiralamal__Durum__71D1E811` kısıtı `'Aktif'`, `'Tamamlandi'`, `'Iptal'` (ASCII **i**) değerlerine izin verir. `Turkish_CI_AS` collation'da bu iki literal eşleşmediği için güncelleme **547 kısıt ihlali** ile düşer. Ayrıca `IF @Durum = N'Tamamlandı'` kontrolü `'Tamamlandi'` kayıtlarıyla hiç eşleşmez; 50046 "zaten tamamlanmış" hatası hiç tetiklenmez. | **Kiralamalar → Tamamla** "Kısıt İhlali (Veritabanı Kuralı)" mesajı verir. Düzeltme: SP içindeki `N'Tamamlandı'` literalini `N'Tamamlandi'` yapmak (2 yerde) veya kısıtı veriyle uyumlu hale getirmek. |
| 2 | `sp_AracBakimDurumuDegistir` | Aktif kiralama kontrolü `ISNULL(Durum, N'Aktif') NOT IN (N'Tamamlandı', N'İptal')` şeklindedir; `'Tamamlandi'` kayıtları bu listede olmadığı için **aktif sayılır**. Kiralama geçmişi olan her araçta 50061 *"Aktif kiralaması olan araç bakıma alınamaz."* hatası oluşur. Ayrıca araç durumunu `N'Bakımda'` (Türkçe **ı**) olarak yazar; `trg_Bakim_AfterInsert`, `trg_Bakim_AfterUpdate` ve `vw_SubeAracOzeti` ASCII `'Bakimda'` beklerken `vw_OperasyonRadar` ve `sp_KiralamaOlustur` Türkçe `N'Bakımda'` bekler. | **Araçlar → Bakıma Al** çoğu araçta 50061 verir; `BakimKayitlari` tetikleyicisiyle araç durumu ASCII `'Bakimda'` olarak yazılır. Düzeltme: literal ve durum değerlerinin tek bir yazımda birleştirilmesi (`Tamamlandi`, `Iptal`, `Bakimda`). |
| 3 | `sp_KiralamaOlustur` · `sp_RezervasyonuKiralamayaCevir` | `@Durum = N'Bakımda'` kontrolü tetikleyicinin yazdığı ASCII `'Bakimda'` değeriyle eşleşmez (50042 tetiklenmez). Aktif kiralama kontrolü `'Tamamlandi'` kayıtlarını dışlamadığı için (50043) ve rezervasyon çakışması kontrolü dönüştürülen rezervasyonun kendisini de kapsadığı için (50044), **Kiralamaya Çevir** rezervasyon kiralamaya dönüştürülemeden hata verir. | **Rezervasyonlar → Kiralamaya Çevir** her zaman hata döndürür. Düzeltme: `N'Tamamlandi'`, `N'Iptal'` literalleri ve dönüştürülen `@RezervasyonID`'nin çakışma kontrolünden hariç tutulması. |
| 4 | `sp_RezervasyonOlustur` | Mevcut kiralama çakışması kontrolü `Durum` filtresi içermez ve tarih aralığı kapsayıcıdır (`<=` / `>=`); aynı araca ait geçmiş bir kiralamayla bir gün bile örtüşen yeni rezervasyon 50023 *"Seçilen tarih aralığında araç zaten kirada."* ile reddedilir. Ayrıca oluşturduğu kayıt `Durum = N'Onaylandı'` iken `sp_KpiOzetGetir` yalnızca `N'Beklemede` olanları bekleyen rezervasyon sayar. | **Rezervasyonlar → Rezervasyon Oluştur** geçmiş kiralamayla örtüşen tarihlerde 50023 verir. |
| 5 | `sp_KpiOzetGetir` · `vw_SubePerformans` | Aynı literal sorunu: `NOT IN (N'Tamamlandı', N'İptal')` ve `= N'Tamamlandı'` ifadeleri `'Tamamlandi'` verisiyle eşleşmez. Bu yüzden "Aktif Kiralama" tüm kayıtları sayar (**80**), "Tamamlanan Ciro" ise **0,00** görünür (gerçek aktif kiralama sayısı 3, tamamlanmış kayıt sayısı 77). | **Genel Bakış** ve **Raporlar → Şube Performansı** görünümün döndürdüğü değeri gösterir. |
| 6 | Mevcut veri (`Kiralamalar`) | `AracID = 1` (15 AB 123) aracı için üç adet `Aktif` kayıt üst üste binmektedir: #2 (20.12.2026 → 23.12.2026), #6 ve #87 (21.12.2026 → 23.12.2026). | **Çakışma Testi Adım 1** "1 araçta çakışan aktif kiralama var" uyarısı verir; Adım 3 yine de 50002 ile **BAŞARILI** olur. |

---

## 📽️ Sunum

Sunumda kullanılabilecek slayt akışı, konuşmacı notları ve canlı demo adımları için [`docs/SUNUM.md`](docs/SUNUM.md) dosyasına bakın.

---

## 📝 Notlar

- `SQLQuery1.sql` **salt okunur** davranır: yalnızca `SELECT` ve `TRY/CATCH` içinde bir `EXEC` çağrısı içerir.
- Adım 3'teki `PRINT` çıktısı, testin sonucunu tek bakışta gösterir.
- Masaüstü uygulaması yalnızca `AracKiralamaUI/` klasöründedir; veritabanı nesneleri bu depo tarafından oluşturulmaz veya değiştirilmez, `AracKiralama14DB` veritabanının kurulu olması gerekir.
