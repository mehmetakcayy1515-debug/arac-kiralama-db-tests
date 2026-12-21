# Araç Kiralama Veritabanı – Çakışma Testleri

`AracKiralama14DB` veritabanındaki **kiralama çakışma kontrolünü** doğrulamak için hazırlanmış T-SQL test betiği.

Aynı aracın aynı tarih aralığında iki kez kiraya verilmesini engelleyen `dbo.sp_KiralamaEkle` saklı yordamının (stored procedure) doğru çalışıp çalışmadığını kontrol eder.

## İçerik

| Dosya | Açıklama |
| --- | --- |
| `SQLQuery1.sql` | Çakışma testlerini içeren T-SQL betiği |

## Betiğin Yaptığı İşlemler

1. **Bütünlük kontrolü** – Aynı araçta birden fazla `Aktif` kiralama kaydı olup olmadığını listeler.
   Beklenen sonuç: **boş sonuç kümesi**.
2. **Referans kaydı** – Test için kullanılacak en güncel `Aktif` kiralama kaydını ve tarih aralığını gösterir.
3. **Çakışma testi** – Aynı araç, aynı tarih aralığı ve farklı müşteri ile `sp_KiralamaEkle` çağrılır.
   Beklenen sonuç: **Hata 50002 – "Bu araç seçilen tarih aralığında zaten kirada veya rezerve."**

## Gereksinimler

- Microsoft SQL Server (2016 veya üzeri)
- `AracKiralama14DB` veritabanı ve aşağıdaki nesneler:
  - `dbo.Araclar`, `dbo.Musteriler`, `dbo.Kiralamalar` tabloları
  - `dbo.sp_KiralamaEkle` saklı yordamı

## Kullanım

1. Betiği SQL Server Management Studio (SSMS) veya Azure Data Studio ile açın.
2. Veritabanı bağlantısını `AracKiralama14DB` olarak seçin.
3. Betiğin tamamını çalıştırın (F5).

Beklenen çıktı (Mesajlar sekmesi):

```
BAŞARILI! Engellenen Hata Kodu: 50002 | Mesaj: Bu araç seçilen tarih aralığında zaten kirada veya rezerve.
```

Eğer `BAŞARISIZ: Çakışan kiralama engellenmedi!` mesajını görüyorsanız çakışma kontrolü çalışmıyor demektir.

## Notlar

- Betik veri **değiştirmez**; sadece `SELECT` ve `TRY/CATCH` içinde bir `EXEC` çağrısı yapar.
- `EXEC` çakışma nedeniyle hata verdiğinde işlem geri alınır, veritabanında kalıcı bir kayıt oluşmaz.
