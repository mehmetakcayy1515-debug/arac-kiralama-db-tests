# 📽️ Sunum Notları – Araç Kiralama Çakışma Testi

Bu dosya, `SQLQuery1.sql` betiğini bir sunumda/ödev tesliminde anlatmak için hazırlanmış slayt akışı ve konuşmacı notlarını içerir.

---

## Slayt Akışı

### Slayt 1 – Kapak
**Başlık:** Araç Kiralama Veritabanı – Çakışma Kontrolü Testi
**Alt başlık:** `AracKiralama14DB` · T-SQL · SQL Server
**Konuşmacı notu:** "Bu çalışmada araç kiralama sistemimizde aynı aracın çakışan tarihlerde iki kez kiraya verilmesini engelleyen mekanizmayı test ediyoruz."

### Slayt 2 – Problem
- Aynı araç iki farklı müşteriye aynı tarihlerde kiralanırsa ne olur?
- Çift rezervasyon, müşteri memnuniyetsizliği ve operasyonel karmaşa.
**Konuşmacı notu:** "Kritik iş kuralı: bir araç, çakışan tarih aralığında yalnızca bir kez kirada olabilir."

### Slayt 3 – Çözüm Mimarisi
- `dbo.sp_KiralamaEkle` saklı yordamı kiralama eklemeden önce tarih çakışmasını kontrol eder.
- Çakışma varsa `THROW 50002` ile özel hata fırlatır.
- Hata mesajı: *"Bu araç seçilen tarih aralığında zaten kirada veya rezerve."*

### Slayt 4 – Test Stratejisi
| # | Adım | Amaç |
| :-: | --- | --- |
| 1 | Bütünlük kontrolü | Mevcut veride çakışan aktif kiralama var mı? |
| 2 | Referans kaydı | Test için güncel bir aktif kiralama seç |
| 3 | Çakışma testi | Aynı araç + aynı tarih aralığı + farklı müşteri ile eklemeyi dene |

### Slayt 5 – Canlı Demo
1. SSMS'te `AracKiralama14DB` veritabanına bağlan.
2. `SQLQuery1.sql` dosyasını aç.
3. **F5** ile çalıştır.
4. Messages sekmesinde şu satırı göster:
   ```
   BAŞARILI! Engellenen Hata Kodu: 50002 | Mesaj: Bu araç seçilen tarih aralığında zaten kirada veya rezerve.
   ```

### Slayt 6 – Sonuçlar
- ✅ Adım 1: Boş sonuç → veride çakışan aktif kiralama yok.
- ✅ Adım 2: Referans kiralama kaydı listelendi.
- ✅ Adım 3: Çakışan kiralama **50002** hatası ile reddedildi.
- ✅ Veritabanında kalıcı değişiklik oluşmadı.

### Slayt 7 – Teknik Detaylar
- `TRY / CATCH` bloğu beklenen hatayı yakalar.
- `ERROR_NUMBER()` ve `ERROR_MESSAGE()` ile hata raporlanır.
- Test `PRINT` çıktısı sayesinde tek bakışta okunur.

### Slayt 8 – Sonuç & Kazanımlar
- İş kuralı veritabanı katmanında garanti altında.
- Test tekrarlanabilir ve veri değiştirmez.
- Aynı yaklaşım diğer iş kuralları için de genişletilebilir.

---

## Olası Sorular ve Kısa Cevaplar

**S: Test neden gerçekten çakışan bir kayıt oluşturmuyor?**
C: Çakışma tespit edilince saklı yordam hata fırlatır ve işlem geri alınır; `CATCH` bloğu yalnızca mesajı yazdırır.

**S: `Hata 50002` ne anlama geliyor?**
C: Uygulama tarafından tanımlanmış özel hata kodu; çakışma durumunu ifade eder.

**S: Test neden mevcut veriye bağımlı?**
C: Gerçek bir aktif kiralama kaydının araç ve tarih bilgilerini referans alarak çakışma senaryosunu birebir tekrar üretir.

**S: Test başarısız olursa ne yapılmalı?**
C: `sp_KiralamaEkle` içindeki çakışma kontrolü (tarih aralığı + durum filtresi) gözden geçirilmelidir.

---

## Sunum Öncesi Kontrol Listesi

- [ ] `AracKiralama14DB` veritabanı erişilebilir durumda
- [ ] `Kiralamalar` tablosunda en az bir `Aktif` kayıt mevcut
- [ ] SSMS açık ve `SQLQuery1.sql` yüklü
- [ ] Mesajlar sekmesi görünür durumda
