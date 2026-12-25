# 🚗 Araç Kiralama Veritabanı – Çakışma Testleri & Masaüstü Uygulaması

![SQL Server](https://img.shields.io/badge/SQL%20Server-2016%2B-CC2927?logo=microsoftsqlserver&logoColor=white)
![T-SQL](https://img.shields.io/badge/Language-T--SQL-4479A1)
![.NET](https://img.shields.io/badge/.NET-10%20%C2%B7%20WinForms-512BD4)
![Test](https://img.shields.io/badge/Test-Çakışma%20Kontrolü-2EA043)
![Tutarlılık](https://img.shields.io/badge/Veritaban%C4%B1-Tutarl%C4%B1%20Veri-0EA5E9)
![Durum](https://img.shields.io/badge/Durum-Haz%C4%B1r-success)

`AracKiralama14DB` veritabanı üzerinde çalışan beş parçalı bir proje:

1. **`AracKiralamaUI`** – Veritabanını görsel bir masaüstü programına dönüştüren C# WinForms uygulaması (Türkçe arayüz, sunuma hazır).
2. **`SQLQuery1.sql`** – Aynı aracın aynı tarih aralığında iki kez kiraya verilmesini engelleyen `dbo.sp_KiralamaEkle` saklı yordamının doğru çalıştığını kanıtlayan T-SQL test betiği. Uygulamadaki **Çakışma Testi** sayfası bu betiğin görsel halidir.
3. **`SQL_Duzeltmeler.sql`** – Veritabanındaki durum literali tutarsızlıklarını, çakışma mantığı hatalarını, sabit değerli raporu ve tutarsız veriyi tek betikle düzelten (idempotent) geçiş betiği.
4. **`SQL_Veritabani_Semasi.sql`** – Canlı `AracKiralama14DB` veritabanından üretilen tam şema ve nesneler betiği: 17 tablo, kısıtlar, 8 index, 18 görünüm, 22 saklı yordam ve 5 tetikleyici. Yeniden çalıştırılabilir; mevcut tabloları/verileri silmez, yordam/görünüm/tetikleyicileri `CREATE OR ALTER` ile günceller.
5. **`AracKiralamaTasarim`** – Kapak/sunum görselini **tamamen C# WinForms ve GDI+ ile çizen** masaüstü aracı (HTML/CSS yok). Normal çalıştırıldığında canlı, etkileşimli `AracKiralamaUI` uygulamasını açar; `--tasarim` ile poster önizlemesi, `--export` ile 3840×2160 PNG üretir.

> **Kısa özet:** Test, mevcut bir `Aktif` kiralamayla birebir çakışan yeni bir kiralama oluşturmaya çalışır. Sistem bunu **Hata 50002** ile reddederse çakışma kontrolü doğru çalışıyor demektir. Veritabanı tutarlılık düzeltmeleri uygulandıktan sonra Adım 1 artık **boş sonuç** döner; çakışan aktif kayıt yoktur.

---

## 🎨 Arayüz Tasarım Görseli

![Araç Kiralama Yönetim Sistemi – Güncel Arayüz](docs/arayuz-tasarimi.png)

Sunum kapağı olarak kullanılabilecek 3840×2160 tasarım görseli: gerçek `AracKiralama14DB` verisiyle güncel **Araçlar** sayfası (13 Müsait · 2 Kirada) ve sağda **YENİ** olarak eklenen **Veritabanı Tutarlılığı** paneli (`SQL_Duzeltmeler.sql` özeti, Çakışma Testi sonucu ve 12 saklı yordam / 3 tetikleyici / 2 görünüm / 3 CHECK kısıtı).

Görsel, tarayıcıda HTML/CSS ile değil, **C# WinForms (GDI+) projesi [`AracKiralamaTasarim`](AracKiralamaTasarim/) ile** çizilir: tüm şekiller, gradyanlar, gölgeler, vektör ikonlar, yazı tipleri ve tablo satırları `System.Drawing` çağrılarıyla üretilir; araç listesi ve özet sayılar canlı veritabanından okunur. Ayrıntılar için *Görsel Tasarım Üreticisi* bölümüne bakın.

---

## 📸 Ekran Görüntüleri

Gerçek `AracKiralama14DB` verisiyle alınmıştır (1400×800).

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

Veritabanındaki tabloları, görünümleri, saklı yordamları ve tetikleyicileri tek bir modern arayüzden kullanılabilir hale getirir. Uygulama **kendi başına şema oluşturmaz veya değiştirmez**; tüm işlemler saklı yordamlar ve parametreli sorgularla yürütülür. Şema ve veri tutarlılığı düzeltmeleri [`SQL_Duzeltmeler.sql`](SQL_Duzeltmeler.sql) betiğiyle bir kez uygulanır (bkz. *Veritabanı Tutarlılığı ve Yapılan Düzeltmeler*).

### Sayfalar

| Sayfa | Neler yapılabilir? | Kullanılan veritabanı nesneleri |
| --- | --- | --- |
| **📊 Genel Bakış** | KPI kartları (toplam/müsait araç, aktif kiralama, bekleyen rezervasyon, toplam ciro); filo durum panosu, operasyon radarı (ilk 8 risk), şube performansı, ödeme tipi özeti | `sp_KpiOzetGetir`, `vw_FiloDurumPanosu`, `vw_OperasyonRadar`, `vw_SubePerformans`, `vw_OdemeTipiOzeti` |
| **🚗 Araçlar** | Plaka/durum arama (`sp_AracListele`), "Sadece müsait" filtresi, segment sekmeleri (Ekonomik / Orta / Lüks), özet görünümler (Fiyat, Şube, Performans, Durum Logları), **Bakıma Al / Bakımdan Çıkar** | `Araclar`, `AracMarkalari`, `AracModelleri`, `AracDurumLoglari`, `sp_AracListele`, `sp_AracBakimDurumuDegistir`, `vw_AracFiyatOzeti`, `vw_SubeAracOzeti`, `vw_AracPerformansOzeti` |
| **📄 Kiralamalar** | Durum filtreleri (Tümü / Aktif / İptal / Tamamlandı – mevcut durumlardan otomatik), seçili kiralamayı **Tamamla**, **süre uzat**, çakışma kontrollü **Yeni Kiralama** formu (gün × ücret otomatik hesap) | `sp_KiralamaListele`, `sp_KiralamaEkle`, `sp_KiralamaUzati`, `sp_KiralamaTamamla`, `Kiralamalar`, `Araclar`, `Musteriler`, `Personel`, `Subeler` |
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
- **Veriye sadık görünüm** – Veritabanındaki kanonik durum değerleri (`Aktif`, `Tamamlandı`, `İptal`, `Müsait`, `Kirada`, `Bakımda`, `Beklemede`, `Onaylandı`, `Kiralamaya Dönüştü`) olduğu gibi korunur; yalnızca renklendirme için normalize edilir. `bit` kolonları (ör. `TamamlandiMi`) yeşil **✔ Evet / ✖ Hayır** metni olarak gösterilir. Tarihler `dd.MM.yyyy`, tutarlar `1.234,56 ₺` biçimindedir.
- **Ölçekleme** – Sabit piksel yerleşimi için süreç DPI'dan bağımsız çalışır (`ApplicationHighDpiMode=DpiUnaware`); Windows, %125 gibi ölçeklemelerde pencereyi kendisi büyütür. Pencere açılışta ekranın çalışma alanına sığdırılır.
- **Güvenli işlemler** – Tüm parametreler `SqlParameter` ile geçirilir. Çakışma Testi Adım 3, `sp_KiralamaEkle`'yi istemci tarafında açılan bir işlem (`BeginTransaction`) içinde çağırır ve sonuç ne olursa olsun `Rollback` eder; yani yordam çakışmayı engellemese bile test kaydı veritabanında kalmaz.
- **Komut dışı doğrulama** – Çakışma Testi başarı ölçütü `SqlException.Number == 50002`'dir; diğer hatalar "beklenmeyen hata" olarak raporlanır.

### 📂 Proje Yapısı

```
arac-kiralama-db-tests/
├── README.md                     # Bu dosya
├── SQLQuery1.sql                 # Çakışma testi betiği (SSMS)
├── SQL_Duzeltmeler.sql           # Veritabanı tutarlılık düzeltmeleri (idempotent geçiş betiği)
├── SQL_Veritabani_Semasi.sql     # Tam şema ve tüm nesneler (canlı DB'den üretildi, yeniden çalıştırılabilir)
├── Sunum/                        # Sunuma hazır tek klasör (görsel + tüm SQL kodları + ekran görüntüleri + uygulama + dokümanlar)
├── docs/
│   ├── SUNUM.md                  # Slayt akışı ve sunum notları
│   ├── arayuz-tasarimi.png       # 3840×2160 tasarım görseli (AracKiralamaTasarim ile üretildi)
│   └── screenshots/              # Uygulama ekran görüntüleri (1400×800)
├── AracKiralamaUI/               # C# WinForms masaüstü uygulaması
│   ├── AracKiralamaUI.csproj
│   ├── Program.cs                # Giriş noktası
│   ├── MainForm.cs               # Kenar çubuğu, üst çubuk, durum çubuğu, sayfa yönlendirme
│   ├── Theme.cs                  # Renk ve yazı tipi paleti
│   ├── Ui.cs                     # Ortak kontroller (buton, kart, grid, combo, alanlar)
│   ├── Db.cs                     # SQL Server erişim katmanı (Query / Sp / Exec / ExecSql)
│   ├── PageBase.cs               # Sayfa tabanı ve düzen yardımcıları
│   └── Pages/
│       ├── DashboardPage.cs      # Genel Bakış
│       ├── AraclarPage.cs        # Araçlar
│       ├── KiralamalarPage.cs    # Kiralamalar
│       ├── RezervasyonlarPage.cs # Rezervasyonlar
│       ├── MusterilerPage.cs     # Müşteriler
│       ├── OdemelerPage.cs       # Ödemeler
│       ├── BakimPage.cs          # Bakım
│       ├── RaporlarPage.cs       # Raporlar
│       └── CakismaTestiPage.cs   # Çakışma Testi
└── AracKiralamaTasarim/          # C# WinForms (GDI+) görsel tasarım üreticisi
    ├── AracKiralamaTasarim.sln
    ├── AracKiralamaTasarim.csproj
    ├── Program.cs                # Varsayılan: canlı uygulama · --tasarim: poster önizleme · --export: PNG
    ├── PosterData.cs             # Canlı DB sorguları + gömülü yedek anlık görüntü
    ├── PosterRenderer.cs         # 1920×1080 tuvalin GDI+ ile çizimi
    ├── Draw.cs                   # Yuvarlatılmış şekil, gradyan, gölge, ikon yardımcıları
    └── TasarimForm.cs            # Önizleme, "PNG Kaydet", "Canlı Uygulamayı Aç", "Yenile"
```

---

## 🖼️ Görsel Tasarım Üreticisi (`AracKiralamaTasarim`)

`docs/arayuz-tasarimi.png` görseli HTML/CSS ile değil, Visual Studio'da açılabilen **C# WinForms** projesiyle üretilir. Proje `System.Drawing` (GDI+) kullanır; harici tarayıcı, HTML motoru veya resim şablonu yoktur:

- **`PosterRenderer.cs`** – 1920×1080 mantıksal tuvali çizer: koyu gradyan arka plan, 64 px ızgara, başlık ve rozet, gerçek verilerle **Araçlar** sayfasının pencere görünümü (kenar çubuğu, araç çubuğu, segment hapları, 15 satırlık filo tablosu, durum çubuğu), sağda **YENİ — Veritabanı Tutarlılığı** paneli ve alt bilgi şeridi. 2× ölçekle 3840×2160 PNG üretir.
- **`Draw.cs`** – Yuvarlatılmış dikdörtgen, doğrusal/radyal gradyan, yumuşak gölge, harf aralıklı metin, zengin metin sarma ve araç/panolar/takvim/kalkan gibi **vektör ikonlar** (emoji yerine çizgi ikonlar).
- **`PosterData.cs`** – Verileri canlı `AracKiralama14DB` veritabanından okur (`Araclar` + `AracModelleri` + `AracMarkalari`, `Kiralamalar`, `Rezervasyonlar`, `sp_KpiOzetGetir`). Veritabanına ulaşılamazsa aynı verinin gömülü anlık görüntüsünü kullanır. Bağlantı dizesi `ARAC_CONNSTR` ile değiştirilebilir.
- **`TasarimForm.cs`** – Poster modundaki pencerede 1920×1080 önizleme gösterir; **PNG Kaydet** (Ctrl+S) 3840×2160 kaydeder, **Veritabanından Yenile** verileri yeniden okur, **Canlı Uygulamayı Aç** gerçek etkileşimli uygulamayı başlatır.
- **Varsayılan çalışma modu** – Proje Visual Studio'da **F5** ile çalıştırıldığında resim değil, `AracKiralamaUI` projesindeki gerçek ve etkileşimli uygulama açılır: 9 sayfa, tüm düğmeler, filtreler, formlar ve canlı veritabanı işlemleri aktiftir. Poster önizlemesi `--tasarim` anahtarıyla açılır.

### Çalıştırma

```powershell
cd AracKiralamaTasarim
dotnet run                                   # canlı, etkileşimli uygulama (tüm sayfalar aktif)
dotnet run -- --tasarim                      # poster önizleme penceresi (PNG Kaydet / Yenile)
dotnet run -- --export ..\docs\arayuz-tasarimi.png --scale 2   # doğrudan 3840×2160 PNG
```

Sunum klasöründeki `05 - Uygulama\GorselTasarim\TasarimiUret.bat` aynı programı `--export` ile çalıştırarak kök dizindeki `01 - Görsel Tasarım.png` dosyasını günceller; `TasarimOnizle.bat` `--tasarim` ile poster önizleme penceresini açar. Etkileşimli uygulamayı açmak için `05 - Uygulama\Calistir.bat` kullanılır.

---

## 🛠️ Veritabanı Tutarlılığı ve Yapılan Düzeltmeler (`SQL_Duzeltmeler.sql`)

Önceki sürümde tespit edilen veritabanı kaynaklı sorunlar belgelemekle kalınmamış, [`SQL_Duzeltmeler.sql`](SQL_Duzeltmeler.sql) betiğiyle giderilmiş ve betik canlı `AracKiralama14DB` veritabanına uygulanmıştır. Betik **tekrar çalıştırılabilir (idempotent)** yazılmıştır; SSMS'te `AracKiralama14DB` seçiliyken F5 ile çalıştırılır.

### 1. Kanonik durum değerleri ve kısıtlar

| Tablo / Kolon | Kanonik değerler | Kısıt / Varsayılan |
| --- | --- | --- |
| `Kiralamalar.Durum` | `Aktif` · `Tamamlandı` · `İptal` | `CK_Kiralamalar_Durum` |
| `Araclar.Durum` | `Müsait` · `Kirada` · `Bakımda` | `CK_Araclar_Durum` + `DF_Araclar_Durum = N'Müsait'` |
| `Rezervasyonlar.Durum` | `Beklemede` · `Onaylandı` · `İptal` · `Kiralamaya Dönüştü` | `CK_Rezervasyonlar_Durum` |
| `Odemeler.OdemeTipi` | `Nakit` · `KrediKarti` · `Havale` | mevcut kural korunur |
| `Kiralamalar.OdemeTipi` | `Nakit` · `Kart` | mevcut kural korunur |

Eski ASCII veriler (`Tamamlandi` → `Tamamlandı`, `Iptal` → `İptal`, `Musait` → `Müsait`, `Bakimda` → `Bakımda`) veri dönüşümüyle taşınmış, `AracDurumLoglari` geçmişi de aynı kanonik değerlere normalize edilmiştir.

### 2. Çakışma kuralı (tüm yordamlarda ortak)

- Tarih aralıkları **yarı açık** `[Baslangic, Bitis)` olarak karşılaştırılır: `@Bas < k.Bitis AND @Bit > k.Baslangic`. Böylece aynı gün iade edilen araç aynı gün yeniden kiralanabilir.
- Yalnızca **aktif** kayıtlar engel sayılır: kiralamalarda `Durum = N'Aktif`, rezervasyonlarda `Durum IN (N'Beklemede', N'Onaylandı')`. Tamamlanmış/iptal kayıtlar geçmişte kaldığı için çakışma oluşturmaz.
- Yeni kayıt oluştururken `BitisTarihi > BaslangicTarihi` zorunludur (aksi halde `50001` / `50020` / `50040`).
- `sp_KiralamaOlustur` yeni isteğe bağlı `@RezervasyonID INT = NULL` parametresini alır; rezervasyon dönüştürülürken rezervasyonun kendisi çakışma kontrolünden hariç tutulur.

### 3. Saklı yordamlar

| Saklı yordam | Yapılan düzeltme |
| --- | --- |
| `sp_KiralamaEkle` | Araç varlığı (`50006`) ve `Bakımda` kontrolü (`50007`), aktif kiralama + aktif rezervasyon çakışması (`50002`), yeni kiralama için `KiralamaLog` kaydı |
| `sp_KiralamaOlustur` | `Bakımda` literali düzeltildi, yalnızca aktif kayıtlar çakışma sayılır, dönüştürülen rezervasyon `@RezervasyonID` ile hariç tutulur |
| `sp_KiralamaTamamla` | `N'Tamamlandı'` yazımı, zaten tamamlanmış (`50046`), iptal edilmiş (`50047`) ve başlangıçtan önce teslim (`50048`) kontrolleri; araç yalnızca başka aktif kiralama yoksa ve `Bakımda` değilse `Müsait` yapılır |
| `sp_KiralamaUzati` | Sadece aktif kiralama uzatılabilir (`50064`); diğer aktif kiralamalarla (`50065`) ve aktif rezervasyonlarla (`50066`) çakışma kontrolü |
| `sp_AracBakimDurumuDegistir` | Aktif kiralama kontrolü `ISNULL(Durum, N'Aktif') = N'Aktif` ile düzeltildi (`50061`); bakımdan çıkınca araç durumu aktif kiralamaya göre `Kirada`/`Müsait` yapılır |
| `sp_BakimTamamla` | Kayıt yoksa `50071`; tamamlanan bakım tetikleyiciyle araç durumunu günceller |
| `sp_RezervasyonOlustur` | Yalnızca aktif kiralama/rezervasyon çakışması, yarı açık aralık, `Bitis > Baslangic` (`50020`), yeni kayıt `N'Onaylandı'` |
| `sp_RezervasyonIptalEt` | Sadece `Beklemede` / `Onaylandı` rezervasyonlar iptal edilebilir (`50033`) |
| `sp_RezervasyonuKiralamayaCevir` | `sp_KiralamaOlustur`'a `@RezervasyonID` geçirilir; başarıda durum `N'Kiralamaya Dönüştü'` olur |
| `sp_KpiOzetGetir` | `AktifKiralama` = kanonik `Aktif`; `BekleyenRezervasyon` = `Beklemede` + `Onaylandı`; `ToplamCiro` iptalleri dışlar |
| `sp_Rapor_EnCokKiralayanMusteriler` | Sabit `68543` tutarı kaldırıldı; toplam harcama `Kiralamalar.ToplamTutar` üzerinden hesaplanır (iptaller hariç) |
| `sp_Rapor_EnPahaliAraclar` | İptal kiralamalar sayılmaz; araç durumu kanonik değerlerle döner |

### 4. Tetikleyiciler ve görünümler

- `trg_Bakim_AfterInsert` – aktif kiralaması olan araç bakıma alınamaz (`50061`); aksi halde araç `N'Bakımda'` olur.
- `trg_Bakim_AfterUpdate` – açık bakım kaydı ve aktif kiralama kalmadıysa araç `N'Müsait'` olur.
- `trg_Kiralamalar_AfterInsert` – `Bakımda` araç kiralanamaz (`50007`); aktif kiralama aracı `Kirada` yapar.
- `trg_Kiralamalar_DurumSenkron` ve `trg_Araclar_DurumLog` mevcut haliyle tutarlıdır; durum değişiklikleri `KiralamaLog` ve `AracDurumLoglari`'na yazılır.
- `vw_SubeAracOzeti` – `N'Müsait'`, `N'Kirada'`, `N'Bakımda'` literalleriyle yeniden oluşturuldu.
- `vw_SubePerformans` – `LEFT JOIN` nedeniyle kiralaması olmayan şubede `NULL` durumun aktif sayılması engellendi (`k.KiralamaID IS NOT NULL`).

### 5. Veri temizliği (uygulanan)

- `AracID = 1` (15 AB 123) için üst üste binen aktif kiralamalardan **#87 tek aktif kayıt** olarak bırakıldı; **#2** ve **#6** `İptal` yapıldı (tetikleyici `KiralamaLog`'a yazdı).
- #2'ye bağlı **ödeme** (`Odemeler`) ve **ek hizmet** (`KiralamaEkHizmetleri`) kayıtları **#87**'ye taşındı; ödeme `3.000,00 ₺`, `KrediKarti`, `21.12.2026 10:00` olarak güncellendi.
- Geçmiş tarihli **31 bakım kaydının tamamı** `TamamlandiMi = 1` yapıldı (açık bakım yok).
- `AracDurumLoglari` geçmişi kanonik Türkçe değerlere normalize edildi; araç durumları aktif kiralamalarla eşitlendi (`15 AB 123` → `Kirada`, diğerleri `Müsait`).

### 6. Güncel veri özeti (canlı veritabanı)

| Tablo / Ölçüt | Değer |
| --- | --- |
| `Araclar` | 15 araç · **13 Müsait**, **2 Kirada** (15 AB 123, 06AUD604), 0 Bakımda |
| `Kiralamalar` | 81 kayıt · **77 Tamamlandı** (75.980,00 ₺) · **2 Aktif** (#87 – 3.000,00 ₺, #89 – 17.400,00 ₺) · **2 İptal** |
| `Rezervasyonlar` | 1 kayıt (#2 – `Kiralamaya Dönüştü`) |
| `Odemeler` | 1 kayıt (#87 – 3.000,00 ₺ – `KrediKarti`) |
| `BakimKayitlari` | 31 kayıt – tamamı tamamlandı |
| KPI (`sp_KpiOzetGetir`) | Toplam Araç **15** · Müsait **13** · Aktif Kiralama **2** · Bekleyen Rezervasyon **0** · Toplam Ciro **96.380,00 ₺** |

### 7. Doğrulama

Düzeltmeler, her test bloğu sonunda `ROLLBACK` yapan otomatik testlerle doğrulanmıştır: aynı gün oluşturma (`50001` / `50020` / `50040`), aktif kiralama/rezervasyon çakışması (`50002`, `50022`, `50023`, `50043`, `50044`), bakımdaki aracın kiralanamaması (`50007`, `50042`), aktif kiralamalı aracın bakıma alınamaması (`50061`), tamamlanmış/iptal kiralamada durum korumaları (`50046`, `50047`, `50064`), teslim tarihi başlangıçtan önce olamaz (`50048`), süre uzatma çakışmaları (`50065`, `50066`), rezervasyon oluşturma → kiralamaya dönüştürme → süre uzatma → tamamlama ve bakım akışları uçtan uca başarılı olmuştur. Testler veride kalıcı değişiklik bırakmaz.

---

## 🧪 SQL Çakışma Testi (`SQLQuery1.sql`)

### 📌 Amaç

Araç kiralama sistemlerinde en kritik iş kuralı, aynı aracın çakışan tarihlerde birden fazla kez kiraya verilmemesidir. Bu proje, ilgili iş kuralının veritabanı katmanında gerçekten uygulandığını **tek betikle, tekrarlanabilir ve veri değiştirmeden** doğrular.

### 🧪 Test Senaryosu

| # | Adım | Ne Kontrol Edilir? | Beklenen Sonuç |
| :-: | --- | --- | --- |
| 1 | **Bütünlük Kontrolü** | Aynı araçta birden fazla `Aktif` kiralama var mı? | Boş sonuç kümesi (0 satır) |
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

**Results (Adım 2) – mevcut veriyle örnek:**

| KiralamaID | AracID | MusteriID | BaslangicTarihi | BitisTarihi | Durum |
| :-: | :-: | :-: | --- | --- | :-: |
| 89 | 11 | 8 | 2026-12-22 | 2026-12-25 | Aktif |

> ❌ `BAŞARISIZ: Çakışan kiralama engellenmedi!` mesajı görülürse çakışma kontrolü çalışmıyor demektir.
> ℹ️ Adım 2, `Durum = N'Aktif'` ve `KiralamaID DESC` sırasına göre en güncel aktif kaydı seçer; veri değiştikçe ID/tarih değişebilir. Adım 1 artık her zaman boş döner (çakışan aktif kayıt yoktur).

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

## 📦 Sunum Paketi (`Sunum/`)

Sunumda hocaya göstermek için tüm parçaları tek klasörde toplayan paket (masaüstündeki `AracKiralama-Sunum` klasörünün birebir aynısı):

| Klasör / Dosya | İçerik |
| --- | --- |
| `01 - Görsel Tasarım.png` | 3840×2160 arayüz tasarım görseli — `AracKiralamaTasarim` C# WinForms (GDI+) projesiyle üretildi |
| `02 - SQL Kodları/` | `00 - TÜM SQL KODLARI.sql` (şema + düzeltmeler + test, tek dosya), `01 - Veritabanı Şeması ve Nesneler.sql`, `02 - SQL_Düzeltmeler.sql`, `03 - SQLQuery1 - Çakışma Testi.sql` |
| `03 - Ekran Görüntüleri/` | Uygulamanın 9 sayfasının ekran görüntüsü |
| `04 - Sunum ve Dokümanlar/` | `SUNUM.md`, `README.md` |
| `05 - Uygulama/` | `Calistir.bat`, çalışan program (`Calisan_Program/`), C# kaynak kodları (`AracKiralamaUI_Kaynak/`) ve görsel üretici (`GorselTasarim/`: `TasarimiUret.bat`, `TasarimOnizle.bat`, çalışan program + C# kaynakları) |
| `OKUBENI.txt` | Hocaya gösterirken izlenecek sıra ve güncel veritabanı özeti |

`00 - TÜM SQL KODLARI.sql` canlı veritabanında test edilmiştir: **0 hata**, veri değişmez, beklenen çıktı `BAŞARILI! Engellenen Hata Kodu: 50002 ...` olur.

---

## 📽️ Sunum

Sunumda kullanılabilecek slayt akışı, konuşmacı notları ve canlı demo adımları için [`docs/SUNUM.md`](docs/SUNUM.md) dosyasına bakın. Kapak görseli için [`docs/arayuz-tasarimi.png`](docs/arayuz-tasarimi.png) kullanılabilir.

---

## 📝 Notlar

- `SQLQuery1.sql` **salt okunur** davranır: yalnızca `SELECT` ve `TRY/CATCH` içinde bir `EXEC` çağrısı içerir.
- Adım 3'teki `PRINT` çıktısı, testin sonucunu tek bakışta gösterir.
- `SQL_Duzeltmeler.sql` veritabanı nesnelerini (kısıt, yordam, tetikleyici, görünüm) ve tutarsız veriyi düzelten **tek seferlik geçiş betiğidir**; idempotent olduğu için güvenle tekrar çalıştırılabilir. Masaüstü uygulaması şema oluşturmaz/değiştirmez; `AracKiralama14DB` veritabanının kurulu olması ve bu betiğin uygulanmış olması gerekir.
