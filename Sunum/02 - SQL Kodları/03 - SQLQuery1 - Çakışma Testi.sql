USE AracKiralama14DB;
GO

-- 1. Şu an aynı araçta 1'den fazla "Aktif" kiralama kalmış mı? (Sonuç BOŞ dönmeli)
SELECT AracID, COUNT(*) AS AktifKiralamaSayisi
FROM dbo.Kiralamalar
WHERE Durum = N'Aktif'
GROUP BY AracID
HAVING COUNT(*) > 1;
GO

-- 2. Test için mevcut ilk Aktif kiralama kaydını ve tarih aralığını görelim
SELECT TOP 1
    KiralamaID, AracID, MusteriID, BaslangicTarihi, BitisTarihi, Durum
FROM dbo.Kiralamalar
WHERE Durum = N'Aktif'
ORDER BY KiralamaID DESC;
GO

-- 3. Çakışma Testi (Örnek: ID'leri yukarıdaki çıktıdan kontrol edip çalıştır)
-- Beklenen sonuç: Hata 50002 -> "Bu araç seçilen tarih aralığında zaten kirada veya rezerve."
DECLARE @TestAracID INT = (SELECT TOP 1 AracID FROM dbo.Kiralamalar WHERE Durum = N'Aktif' ORDER BY KiralamaID DESC);
DECLARE @TestBas DATETIME = (SELECT TOP 1 BaslangicTarihi FROM dbo.Kiralamalar WHERE Durum = N'Aktif' ORDER BY KiralamaID DESC);
DECLARE @TestBit DATETIME = (SELECT TOP 1 BitisTarihi FROM dbo.Kiralamalar WHERE Durum = N'Aktif' ORDER BY KiralamaID DESC);
DECLARE @FarkliMusteriID INT = (SELECT TOP 1 MusteriID FROM dbo.Musteriler ORDER BY MusteriID DESC);
DECLARE @PersonelID INT = (SELECT TOP 1 PersonelID FROM dbo.Kiralamalar WHERE Durum = N'Aktif');
DECLARE @SubeID INT = (SELECT TOP 1 AlisSubeID FROM dbo.Kiralamalar WHERE Durum = N'Aktif');

BEGIN TRY
    EXEC dbo.sp_KiralamaEkle
        @AracID = @TestAracID,
        @MusteriID = @FarkliMusteriID,
        @PersonelID = @PersonelID,
        @AlisSubeID = @SubeID,
        @TeslimSubeID = @SubeID,
        @BaslangicTarihi = @TestBas,
        @BitisTarihi = @TestBit,
        @ToplamTutar = 1500.00,
        @OdemeTipi = N'Kart';

    PRINT N'BAŞARISIZ: Çakışan kiralama engellenmedi!';
END TRY
BEGIN CATCH
    PRINT N'BAŞARILI! Engellenen Hata Kodu: ' + CAST(ERROR_NUMBER() AS NVARCHAR(10))
        + N' | Mesaj: ' + ERROR_MESSAGE();
END CATCH;
GO
