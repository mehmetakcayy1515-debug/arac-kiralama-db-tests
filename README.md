# 🚗 Araç Kiralama Veritabanı – Çakışma Testleri

![SQL Server](https://img.shields.io/badge/SQL%20Server-2016%2B-CC2927?logo=microsoftsqlserver&logoColor=white)
![T-SQL](https://img.shields.io/badge/Language-T--SQL-4479A1)
![Test](https://img.shields.io/badge/Test-Çakışma%20Kontrolü-2EA043)
![Durum](https://img.shields.io/badge/Durum-Hazır-success)

`AracKiralama14DB` veritabanında, **aynı aracın aynı tarih aralığında iki kez kiraya verilmesini engelleyen** `dbo.sp_KiralamaEkle` saklı yordamının doğru çalıştığını kanıtlayan T-SQL test betiği.

> **Kısa özet:** Test, mevcut bir `Aktif` kiralamayla birebir çakışan yeni bir kiralama oluşturmaya çalışır. Sistem bunu **Hata 50002** ile reddederse çakışma kontrolü doğru çalışıyor demektir.

---

## 📌 Amaç

Araç kiralama sistemlerinde en kritik iş kuralı, aynı aracın çakışan tarihlerde birden fazla kez kiraya verilmemesidir. Bu proje, ilgili iş kuralının veritabanı katmanında gerçekten uygulandığını **tek betikle, tekrarlanabilir ve veri değiştirmeden** doğrular.

---

## 🧪 Test Senaryosu

| # | Adım | Ne Kontrol Edilir? | Beklenen Sonuç |
| :-: | --- | --- | --- |
| 1 | **Bütünlük Kontrolü** | Aynı araçta birden fazla `Aktif` kiralama var mı? | Boş sonuç kümesi |
| 2 | **Referans Kaydı** | Testte kullanılacak en güncel `Aktif` kiralama ve tarih aralığı | Tek satırlık kayıt |
| 3 | **Çakışma Testi** | Aynı araç + aynı tarih aralığı + farklı müşteri ile `sp_KiralamaEkle` çağrısı | **Hata 50002** – kiralama reddedilir |

---

## 📂 Proje Yapısı

```
arac-kiralama-db-tests/
├── README.md            # Bu dosya – proje tanıtımı
├── SQLQuery1.sql        # Çakışma testi betiği
└── docs/
    └── SUNUM.md         # Slayt akışı ve sunum notları
```

---

## ⚙️ Gereksinimler

- Microsoft SQL Server 2016 veya üzeri
- `AracKiralama14DB` veritabanı
- İlgili veritabanı nesneleri:
  - `dbo.Araclar`, `dbo.Musteriler`, `dbo.Kiralamalar` tabloları
  - `dbo.sp_KiralamaEkle` saklı yordamı

---

## 🚀 Kullanım

1. Betiği **SQL Server Management Studio (SSMS)** veya **Azure Data Studio** ile açın.
2. Bağlantıyı `AracKiralama14DB` veritabanına yapın.
3. `SQLQuery1.sql` dosyasının tamamını çalıştırın (**F5**).
4. **Messages** sekmesindeki çıktıyı kontrol edin.

---

## ✅ Beklenen Çıktı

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
| … | … | … | … | … | Aktif |

> ❌ `BAŞARISIZ: Çakışan kiralama engellenmedi!` mesajı görülürse çakışma kontrolü çalışmıyor demektir.

---

## 🧠 Nasıl Çalışır?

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

## 📽️ Sunum

Sunumda kullanılabilecek slayt akışı, konuşmacı notları ve canlı demo adımları için [`docs/SUNUM.md`](docs/SUNUM.md) dosyasına bakın.

---

## 📝 Notlar

- Betik **salt okunur** davranır: yalnızca `SELECT` ve `TRY/CATCH` içinde bir `EXEC` çağrısı içerir.
- Adım 3'teki `PRINT` çıktısı, testin sonucunu tek bakışta gösterir.
