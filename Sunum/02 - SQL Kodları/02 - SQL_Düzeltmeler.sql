/* ============================================================================
   AracKiralama14DB - Veritabani Tutarlilik ve Mantik Duzeltmeleri
   ----------------------------------------------------------------------------
   Bu betik su sorunlari giderir:
     1) Durum literallerindeki Turkce/ASCII tutarsizligi
        (Tamamlandi / Tamamlandı, Iptal / İptal, Musait / Müsait, Bakimda / Bakımda)
     2) Mükerrer aktif kiralamalar (#2, #6) ve bunlara bagli tutarsiz odeme
     3) Gecmisi kalmis ama "tamamlanmadi" gorunen bakim kayitlari
     4) Cakisma kontrollerindeki mantik hatalari (kapsayici tarih araliklari,
        tamamlanmis/iptal kayitlarin aktif sayilmasi, donusturulen rezervasyonun
        kendi cakismasi, rezervasyona donusumde 50044 hatasi)
     5) Sahte sabit deger donen "En Cok Kiralayan Musteriler" raporu
     6) Eksik CHECK kisitlari (Araclar.Durum, Rezervasyonlar.Durum)

   Betik tekrar calistirilabilir (idempotent) yazilmistir.
   Uygulama: SSMS'te AracKiralama14DB seciliyken F5.
   ============================================================================ */

USE AracKiralama14DB;
GO

SET NOCOUNT ON;
GO

/* ============================================================================
   1) KISITLAR VE VARSAYILAN DEGERLER
   ============================================================================ */

-- 1.1 Kiralamalar.Durum: eski ASCII veriyi Turkce kanonik degere tasi.
--     (Kisit once kaldirilir, cunku eski kisit ASCII degerleri zorunlu tutuyor.)
DECLARE @drop NVARCHAR(MAX) = N'';
SELECT @drop = @drop + N'ALTER TABLE dbo.Kiralamalar DROP CONSTRAINT ' + QUOTENAME(name) + N';'
FROM sys.check_constraints
WHERE parent_object_id = OBJECT_ID(N'dbo.Kiralamalar')
  AND definition LIKE N'%[Durum]%'
  AND name <> N'CK_Kiralamalar_Durum';
IF @drop <> N'' EXEC sp_executesql @drop;
GO

-- Durum literalleri veri donusumu sirasinda tetikleyicinin denetim kaydi uretmemesi icin
-- senkron tetikleyicisi gecici olarak devre disi birakilir.
DISABLE TRIGGER dbo.trg_Kiralamalar_DurumSenkron ON dbo.Kiralamalar;
GO

UPDATE dbo.Kiralamalar SET Durum = N'Tamamlandı' WHERE Durum = N'Tamamlandi';
UPDATE dbo.Kiralamalar SET Durum = N'İptal'      WHERE Durum = N'Iptal';
GO

ENABLE TRIGGER dbo.trg_Kiralamalar_DurumSenkron ON dbo.Kiralamalar;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
               WHERE parent_object_id = OBJECT_ID(N'dbo.Kiralamalar') AND name = N'CK_Kiralamalar_Durum')
    ALTER TABLE dbo.Kiralamalar WITH CHECK ADD CONSTRAINT CK_Kiralamalar_Durum
        CHECK (Durum IN (N'Aktif', N'Tamamlandı', N'İptal'));
GO

-- 1.2 Araclar.Durum: varsayilan degeri N'Müsait' yap ve CHECK kisiti ekle.
UPDATE dbo.Araclar SET Durum = N'Müsait'  WHERE Durum = N'Musait';
UPDATE dbo.Araclar SET Durum = N'Bakımda' WHERE Durum = N'Bakimda';
GO

DECLARE @df NVARCHAR(300);
SELECT @df = N'ALTER TABLE dbo.Araclar DROP CONSTRAINT ' + QUOTENAME(dc.name) + N';'
FROM sys.default_constraints AS dc
WHERE dc.parent_object_id = OBJECT_ID(N'dbo.Araclar')
  AND dc.parent_column_id = COLUMNPROPERTY(OBJECT_ID(N'dbo.Araclar'), N'Durum', 'ColumnId');
IF @df IS NOT NULL EXEC sp_executesql @df;

ALTER TABLE dbo.Araclar ADD CONSTRAINT DF_Araclar_Durum DEFAULT (N'Müsait') FOR Durum;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
               WHERE parent_object_id = OBJECT_ID(N'dbo.Araclar') AND name = N'CK_Araclar_Durum')
    ALTER TABLE dbo.Araclar WITH CHECK ADD CONSTRAINT CK_Araclar_Durum
        CHECK (Durum IN (N'Müsait', N'Kirada', N'Bakımda'));
GO

-- 1.3 Rezervasyonlar.Durum: kanonik degerler icin CHECK kisiti ekle.
UPDATE dbo.Rezervasyonlar SET Durum = N'Kiralamaya Dönüştü' WHERE Durum = N'KiralamayaDonustu';
UPDATE dbo.Rezervasyonlar SET Durum = N'Onaylandı'          WHERE Durum = N'Onaylandi';
UPDATE dbo.Rezervasyonlar SET Durum = N'İptal'              WHERE Durum = N'Iptal';
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
               WHERE parent_object_id = OBJECT_ID(N'dbo.Rezervasyonlar') AND name = N'CK_Rezervasyonlar_Durum')
    ALTER TABLE dbo.Rezervasyonlar WITH CHECK ADD CONSTRAINT CK_Rezervasyonlar_Durum
        CHECK (Durum IN (N'Beklemede', N'Onaylandı', N'İptal', N'Kiralamaya Dönüştü'));
GO

/* ============================================================================
   2) SAKLI YORDAMLAR
   Kanonik durum degerleri:
     Kiralamalar   : Aktif | Tamamlandı | İptal
     Araclar       : Müsait | Kirada | Bakımda
     Rezervasyonlar: Beklemede | Onaylandı | İptal | Kiralamaya Dönüştü
   Tarih araliklari [Baslangic, Bitis) yari-acik aralik olarak karsilastirilir;
   boylece ayni gun iade edilen arac ayni gun yeniden kiralanabilir.
   ============================================================================ */

-- 2.1 Arac bakim durumu degistir
CREATE OR ALTER PROCEDURE dbo.sp_AracBakimDurumuDegistir
    @AracID INT,
    @BakimaAl BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Araclar WHERE AracID = @AracID)
        THROW 50060, N'Belirtilen AracID bulunamadı.', 1;

    IF @BakimaAl = 1 AND EXISTS (
        SELECT 1
        FROM dbo.Kiralamalar
        WHERE AracID = @AracID
          AND ISNULL(Durum, N'Aktif') = N'Aktif'
    )
        THROW 50061, N'Aktif kiralaması olan araç bakıma alınamaz.', 1;

    BEGIN TRAN;

    -- Bakimdan cikariliyorsa acik bakim kayitlari da kapatilir.
    IF @BakimaAl = 0
        UPDATE dbo.BakimKayitlari
        SET TamamlandiMi = 1
        WHERE AracID = @AracID AND TamamlandiMi = 0;

    UPDATE dbo.Araclar
    SET Durum = CASE
                    WHEN @BakimaAl = 1 THEN N'Bakımda'
                    WHEN EXISTS (SELECT 1 FROM dbo.Kiralamalar k
                                 WHERE k.AracID = @AracID AND ISNULL(k.Durum, N'Aktif') = N'Aktif')
                        THEN N'Kirada'
                    ELSE N'Müsait'
                END
    WHERE AracID = @AracID;

    -- Not: KiralamaLog.KiralamaID NOT NULL olduğu için bakım işlemleri buraya yazılmaz;
    -- araç durum değişikliği trg_Araclar_DurumLog tetikleyicisiyle AracDurumLoglari'na işlenir.

    COMMIT TRAN;

    SELECT
        AracID,
        Plaka,
        Durum AS YeniDurum,
        GunlukUcret,
        CASE
            WHEN Durum = N'Bakımda' THEN N'🔧 Serviste'
            WHEN Durum = N'Kirada'  THEN N'🚗 Kirada'
            ELSE N'✅ Hazır'
        END AS Rozet
    FROM dbo.Araclar
    WHERE AracID = @AracID;
END;
GO

-- 2.2 Kiralama ekle (cakisma kontrollu)
CREATE OR ALTER PROCEDURE dbo.sp_KiralamaEkle
    @AracID INT,
    @MusteriID INT,
    @PersonelID INT,
    @AlisSubeID INT,
    @TeslimSubeID INT,
    @BaslangicTarihi DATETIME,
    @BitisTarihi DATETIME,
    @ToplamTutar DECIMAL(18,2),
    @OdemeTipi NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;

    IF @BitisTarihi <= @BaslangicTarihi
        THROW 50001, N'Bitiş tarihi başlangıç tarihinden büyük olmalıdır.', 1;

    DECLARE @AracDurum NVARCHAR(40);
    SELECT @AracDurum = Durum FROM dbo.Araclar WHERE AracID = @AracID;
    IF @AracDurum IS NULL
        THROW 50006, N'Seçilen araç bulunamadı.', 1;
    IF @AracDurum = N'Bakımda'
        THROW 50007, N'Araç şu anda bakımda, kiralanamaz.', 1;

    -- Ayni arac icin cakisan aktif kiralama var mi?
    IF EXISTS (
        SELECT 1
        FROM dbo.Kiralamalar AS k
        WHERE k.AracID = @AracID
          AND ISNULL(k.Durum, N'Aktif') = N'Aktif'
          AND @BaslangicTarihi < k.BitisTarihi
          AND @BitisTarihi > k.BaslangicTarihi
    )
        THROW 50002, N'Bu araç seçilen tarih aralığında zaten kirada veya rezerve.', 1;

    -- Ayni arac icin cakisan aktif rezervasyon var mi?
    IF EXISTS (
        SELECT 1
        FROM dbo.Rezervasyonlar AS r
        WHERE r.AracID = @AracID
          AND r.Durum IN (N'Beklemede', N'Onaylandı')
          AND @BaslangicTarihi < r.BitisTarihi
          AND @BitisTarihi > r.BaslangicTarihi
    )
        THROW 50002, N'Bu araç seçilen tarih aralığında zaten kirada veya rezerve.', 1;

    BEGIN TRY
        BEGIN TRAN;

        INSERT INTO dbo.Kiralamalar (
            AracID, MusteriID, PersonelID, AlisSubeID, TeslimSubeID,
            BaslangicTarihi, BitisTarihi, ToplamTutar, OdemeTipi, Durum
        )
        VALUES (
            @AracID, @MusteriID, @PersonelID, @AlisSubeID, @TeslimSubeID,
            @BaslangicTarihi, @BitisTarihi, @ToplamTutar, @OdemeTipi, N'Aktif'
        );

        DECLARE @YeniID INT = CAST(SCOPE_IDENTITY() AS INT);

        UPDATE dbo.Araclar
        SET Durum = N'Kirada'
        WHERE AracID = @AracID;

        INSERT INTO dbo.KiralamaLog (KiralamaID, AracID, IslemTipi, Aciklama)
        VALUES (@YeniID, @AracID, N'KiralamaEkle', CONCAT(N'Tutar: ', @ToplamTutar, N' TL'));

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH;
END;
GO

-- 2.3 Kiralama olustur (rezervasyondan donusumde @RezervasyonID haric tutulur)
CREATE OR ALTER PROCEDURE dbo.sp_KiralamaOlustur
    @MusteriID INT,
    @AracID INT,
    @PersonelID INT,
    @AlisSubeID INT,
    @TeslimSubeID INT,
    @BaslangicTarihi DATE,
    @BitisTarihi DATE,
    @RezervasyonID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @BitisTarihi <= @BaslangicTarihi
        THROW 50040, N'Bitiş tarihi başlangıç tarihinden büyük olmalıdır.', 1;

    DECLARE @GunlukUcret DECIMAL(18,2), @Durum NVARCHAR(40);
    SELECT @GunlukUcret = GunlukUcret, @Durum = Durum
    FROM dbo.Araclar
    WHERE AracID = @AracID;

    IF @GunlukUcret IS NULL
        THROW 50041, N'Seçilen araç bulunamadı.', 1;

    IF @Durum = N'Bakımda'
        THROW 50042, N'Araç şu anda bakımda, kiralanamaz.', 1;

    -- Aktif kiralama cakismasi (tamamlanmis / iptal kayitlar engel degildir)
    IF EXISTS (
        SELECT 1
        FROM dbo.Kiralamalar
        WHERE AracID = @AracID
          AND ISNULL(Durum, N'Aktif') = N'Aktif'
          AND @BaslangicTarihi < BitisTarihi
          AND @BitisTarihi > BaslangicTarihi
    )
        THROW 50043, N'Seçilen tarih aralığında bu araç için aktif kiralama var.', 1;

    -- Rezervasyon cakismasi (donusturulen rezervasyonun kendisi haric)
    IF EXISTS (
        SELECT 1
        FROM dbo.Rezervasyonlar
        WHERE AracID = @AracID
          AND Durum IN (N'Beklemede', N'Onaylandı')
          AND (@RezervasyonID IS NULL OR RezervasyonID <> @RezervasyonID)
          AND @BaslangicTarihi < BitisTarihi
          AND @BitisTarihi > BaslangicTarihi
    )
        THROW 50044, N'Seçilen tarih aralığında bu araç için rezervasyon bulunuyor.', 1;

    DECLARE @Gun INT = DATEDIFF(DAY, @BaslangicTarihi, @BitisTarihi);
    IF @Gun < 1 SET @Gun = 1;
    DECLARE @Tutar DECIMAL(18,2) = @Gun * @GunlukUcret;

    BEGIN TRY
        BEGIN TRAN;

        INSERT INTO dbo.Kiralamalar (
            MusteriID, AracID, PersonelID, AlisSubeID, TeslimSubeID,
            BaslangicTarihi, BitisTarihi, Durum, ToplamTutar
        )
        VALUES (
            @MusteriID, @AracID, @PersonelID, @AlisSubeID, @TeslimSubeID,
            @BaslangicTarihi, @BitisTarihi, N'Aktif', @Tutar
        );

        DECLARE @YeniID INT = CAST(SCOPE_IDENTITY() AS INT);

        UPDATE dbo.Araclar
        SET Durum = N'Kirada'
        WHERE AracID = @AracID;

        INSERT INTO dbo.KiralamaLog (KiralamaID, AracID, IslemTipi, Aciklama)
        VALUES (@YeniID, @AracID, N'KiralamaOlustur', CONCAT(N'Tutar: ', @Tutar, N' TL'));

        COMMIT TRAN;

        SELECT @YeniID AS YeniKiralamaID, @Gun AS GunSayisi, @Tutar AS HesaplananTutar;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH;
END;
GO

-- 2.4 Kiralamayi tamamla (gecikme farki hesaplar)
CREATE OR ALTER PROCEDURE dbo.sp_KiralamaTamamla
    @KiralamaID INT,
    @TeslimTarihi DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @AracID INT, @Baslangic DATE, @PlanlananBitis DATE, @GunlukUcret DECIMAL(18,2), @Durum NVARCHAR(40);
    DECLARE @FiiliTeslim DATE = ISNULL(@TeslimTarihi, CAST(GETDATE() AS DATE));

    SELECT
        @AracID = k.AracID,
        @Baslangic = k.BaslangicTarihi,
        @PlanlananBitis = k.BitisTarihi,
        @Durum = k.Durum,
        @GunlukUcret = a.GunlukUcret
    FROM dbo.Kiralamalar AS k
    INNER JOIN dbo.Araclar AS a ON a.AracID = k.AracID
    WHERE k.KiralamaID = @KiralamaID;

    IF @AracID IS NULL
        THROW 50045, N'Kiralama kaydı bulunamadı.', 1;

    IF @Durum = N'Tamamlandı'
        THROW 50046, N'Bu kiralama zaten tamamlanmış.', 1;

    IF @Durum = N'İptal'
        THROW 50047, N'İptal edilmiş kiralama tamamlanamaz.', 1;

    IF @FiiliTeslim < @Baslangic
        THROW 50048, N'Teslim tarihi kiralama başlangıcından önce olamaz.', 1;

    DECLARE @Gun INT = DATEDIFF(DAY, @Baslangic, @FiiliTeslim);
    IF @Gun < 1 SET @Gun = 1;

    DECLARE @GecikmeGun INT = CASE WHEN @FiiliTeslim > @PlanlananBitis
                                   THEN DATEDIFF(DAY, @PlanlananBitis, @FiiliTeslim) ELSE 0 END;
    DECLARE @GecikmeBedeli DECIMAL(18,2) = @GecikmeGun * (@GunlukUcret * 0.25);
    DECLARE @ToplamTutar DECIMAL(18,2) = (@Gun * @GunlukUcret) + @GecikmeBedeli;

    BEGIN TRY
        BEGIN TRAN;

        UPDATE dbo.Kiralamalar
        SET BitisTarihi = @FiiliTeslim,
            Durum = N'Tamamlandı',
            ToplamTutar = @ToplamTutar
        WHERE KiralamaID = @KiralamaID;

        -- Arac ancak baska aktif kiralamasi yoksa ve bakimda degilse bosaltilir.
        UPDATE dbo.Araclar
        SET Durum = N'Müsait'
        WHERE AracID = @AracID
          AND Durum <> N'Bakımda'
          AND NOT EXISTS (
              SELECT 1 FROM dbo.Kiralamalar AS k
              WHERE k.AracID = @AracID
                AND k.KiralamaID <> @KiralamaID
                AND ISNULL(k.Durum, N'Aktif') = N'Aktif'
          );

        INSERT INTO dbo.KiralamaLog (KiralamaID, AracID, IslemTipi, Aciklama)
        VALUES (@KiralamaID, @AracID, N'KiralamaTamamla',
                CONCAT(N'Gecikme: ', @GecikmeGun, N' gün | Toplam: ', @ToplamTutar, N' TL'));

        COMMIT TRAN;

        SELECT
            @KiralamaID AS KiralamaID,
            @AracID AS AracID,
            @Gun AS GunSayisi,
            @GecikmeGun AS GecikmeGunu,
            @ToplamTutar AS ToplamTutar;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH;
END;
GO

-- 2.5 Kiralama suresini uzat (yalnizca aktif kiralamalar + cakisma kontrolu)
CREATE OR ALTER PROCEDURE dbo.sp_KiralamaUzati
    @KiralamaID INT,
    @EkGun INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @EkGun <= 0
        THROW 50062, N'Ek gün sayısı 0 dan büyük olmalıdır.', 1;

    DECLARE @Baslangic DATE, @EskiBitis DATE, @AracID INT, @GunlukUcret DECIMAL(18,2),
            @Durum NVARCHAR(40), @YeniBitis DATE, @EskiTutar DECIMAL(18,2), @YeniTutar DECIMAL(18,2);

    SELECT
        @Baslangic = k.BaslangicTarihi,
        @EskiBitis = k.BitisTarihi,
        @AracID = k.AracID,
        @Durum = k.Durum,
        @GunlukUcret = a.GunlukUcret,
        @EskiTutar = ISNULL(k.ToplamTutar, 0)
    FROM dbo.Kiralamalar AS k
    INNER JOIN dbo.Araclar AS a ON a.AracID = k.AracID
    WHERE k.KiralamaID = @KiralamaID;

    IF @AracID IS NULL
        THROW 50063, N'Kiralama kaydı bulunamadı.', 1;

    IF ISNULL(@Durum, N'Aktif') <> N'Aktif'
        THROW 50064, N'Sadece aktif kiralamaların süresi uzatılabilir.', 1;

    SET @YeniBitis = DATEADD(DAY, @EkGun, @EskiBitis);
    SET @YeniTutar = @EskiTutar + (@EkGun * @GunlukUcret);

    IF EXISTS (
        SELECT 1
        FROM dbo.Kiralamalar AS k
        WHERE k.AracID = @AracID
          AND k.KiralamaID <> @KiralamaID
          AND ISNULL(k.Durum, N'Aktif') = N'Aktif'
          AND k.BaslangicTarihi < @YeniBitis
          AND k.BitisTarihi > @Baslangic
    )
        THROW 50065, N'Uzatılan tarih aralığında bu araç için başka bir aktif kiralama var.', 1;

    IF EXISTS (
        SELECT 1
        FROM dbo.Rezervasyonlar AS r
        WHERE r.AracID = @AracID
          AND r.Durum IN (N'Beklemede', N'Onaylandı')
          AND r.BaslangicTarihi < @YeniBitis
          AND r.BitisTarihi > @Baslangic
    )
        THROW 50066, N'Uzatılan tarih aralığında bu araç için rezervasyon var.', 1;

    BEGIN TRY
        BEGIN TRAN;

        UPDATE dbo.Kiralamalar
        SET BitisTarihi = @YeniBitis,
            ToplamTutar = @YeniTutar
        WHERE KiralamaID = @KiralamaID;

        INSERT INTO dbo.KiralamaLog (KiralamaID, AracID, IslemTipi, Aciklama)
        VALUES (
            @KiralamaID,
            @AracID,
            N'SureUzatma',
            CONCAT(CONVERT(NVARCHAR(10), @EskiBitis, 23), N' -> ', CONVERT(NVARCHAR(10), @YeniBitis, 23), N' (+', @EkGun, N' gün)')
        );

        COMMIT TRAN;

        SELECT
            @KiralamaID AS KiralamaID,
            @EskiBitis AS EskiBitisTarihi,
            @YeniBitis AS YeniBitisTarihi,
            @EkGun AS EkGun,
            @EskiTutar AS EskiTutarTL,
            @YeniTutar AS YeniTutarTL;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH;
END;
GO

-- 2.6 KPI ozeti
CREATE OR ALTER PROCEDURE dbo.sp_KpiOzetGetir
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(*) FROM dbo.Araclar) AS ToplamArac,
        (SELECT COUNT(*) FROM dbo.Araclar WHERE Durum = N'Müsait') AS MusaitArac,
        (SELECT COUNT(*) FROM dbo.Kiralamalar WHERE ISNULL(Durum, N'Aktif') = N'Aktif') AS AktifKiralama,
        (SELECT COUNT(*) FROM dbo.Rezervasyonlar WHERE Durum IN (N'Beklemede', N'Onaylandı')) AS BekleyenRezervasyon,
        (SELECT ISNULL(SUM(ISNULL(ToplamTutar, 0)), 0) FROM dbo.Kiralamalar WHERE ISNULL(Durum, N'') <> N'İptal') AS ToplamCiro;
END;
GO

-- 2.7 Bakim tamamla
CREATE OR ALTER PROCEDURE dbo.sp_BakimTamamla
    @BakimID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.BakimKayitlari WHERE BakimID = @BakimID)
        THROW 50071, N'Bakım kaydı bulunamadı.', 1;

    UPDATE dbo.BakimKayitlari
    SET TamamlandiMi = 1
    WHERE BakimID = @BakimID;
END;
GO

-- 2.8 Rezervasyon olustur
CREATE OR ALTER PROCEDURE dbo.sp_RezervasyonOlustur
    @MusteriID INT,
    @AracID INT,
    @SubeID INT,
    @BaslangicTarihi DATE,
    @BitisTarihi DATE
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @BitisTarihi <= @BaslangicTarihi
        THROW 50020, N'Bitiş tarihi başlangıç tarihinden büyük olmalıdır.', 1;

    DECLARE @GunlukUcret DECIMAL(18,2);
    SELECT @GunlukUcret = GunlukUcret FROM dbo.Araclar WHERE AracID = @AracID;

    IF @GunlukUcret IS NULL
        THROW 50021, N'Seçilen araç bulunamadı.', 1;

    -- Aktif rezervasyon cakismasi
    IF EXISTS (
        SELECT 1
        FROM dbo.Rezervasyonlar
        WHERE AracID = @AracID
          AND Durum IN (N'Beklemede', N'Onaylandı')
          AND @BaslangicTarihi < BitisTarihi
          AND @BitisTarihi > BaslangicTarihi
    )
        THROW 50022, N'Seçilen tarih aralığında bu araç için zaten rezervasyon var.', 1;

    -- Aktif kiralama cakismasi (tamamlanmis / iptal kayitlar engel degildir)
    IF EXISTS (
        SELECT 1
        FROM dbo.Kiralamalar
        WHERE AracID = @AracID
          AND ISNULL(Durum, N'Aktif') = N'Aktif'
          AND @BaslangicTarihi < BitisTarihi
          AND @BitisTarihi > BaslangicTarihi
    )
        THROW 50023, N'Seçilen tarih aralığında araç zaten kirada.', 1;

    DECLARE @Gun INT = DATEDIFF(DAY, @BaslangicTarihi, @BitisTarihi);
    IF @Gun < 1 SET @Gun = 1;

    DECLARE @TahminiTutar DECIMAL(18,2) = @Gun * @GunlukUcret;

    INSERT INTO dbo.Rezervasyonlar (
        MusteriID, AracID, SubeID, BaslangicTarihi, BitisTarihi, Durum, TahminiTutar
    )
    VALUES (
        @MusteriID, @AracID, @SubeID, @BaslangicTarihi, @BitisTarihi, N'Onaylandı', @TahminiTutar
    );

    SELECT
        CAST(SCOPE_IDENTITY() AS INT) AS YeniRezervasyonID,
        @Gun AS GunSayisi,
        @TahminiTutar AS TahminiTutar;
END;
GO

-- 2.9 Rezervasyonu iptal et
CREATE OR ALTER PROCEDURE dbo.sp_RezervasyonIptalEt
    @RezervasyonID INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Durum NVARCHAR(40);
    SELECT @Durum = Durum FROM dbo.Rezervasyonlar WHERE RezervasyonID = @RezervasyonID;

    IF @Durum IS NULL
        THROW 50030, N'Rezervasyon kaydı bulunamadı.', 1;

    IF @Durum NOT IN (N'Beklemede', N'Onaylandı')
        THROW 50033, N'Sadece Beklemede veya Onaylandı durumundaki rezervasyonlar iptal edilebilir.', 1;

    UPDATE dbo.Rezervasyonlar
    SET Durum = N'İptal'
    WHERE RezervasyonID = @RezervasyonID;

    SELECT @RezervasyonID AS RezervasyonID, N'İptal' AS YeniDurum;
END;
GO

-- 2.10 Rezervasyonu kiralamaya cevir
CREATE OR ALTER PROCEDURE dbo.sp_RezervasyonuKiralamayaCevir
    @RezervasyonID INT,
    @PersonelID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @MusteriID INT, @AracID INT, @SubeID INT, @Baslangic DATE, @Bitis DATE, @Durum NVARCHAR(40);

    SELECT
        @MusteriID = MusteriID,
        @AracID = AracID,
        @SubeID = SubeID,
        @Baslangic = BaslangicTarihi,
        @Bitis = BitisTarihi,
        @Durum = Durum
    FROM dbo.Rezervasyonlar
    WHERE RezervasyonID = @RezervasyonID;

    IF @AracID IS NULL
        THROW 50031, N'Rezervasyon kaydı bulunamadı.', 1;

    IF @Durum NOT IN (N'Beklemede', N'Onaylandı')
        THROW 50032, N'Sadece Beklemede veya Onaylandı durumundaki rezervasyonlar kiralamaya dönüştürülebilir.', 1;

    BEGIN TRY
        BEGIN TRAN;

        EXEC dbo.sp_KiralamaOlustur
            @MusteriID = @MusteriID,
            @AracID = @AracID,
            @PersonelID = @PersonelID,
            @AlisSubeID = @SubeID,
            @TeslimSubeID = @SubeID,
            @BaslangicTarihi = @Baslangic,
            @BitisTarihi = @Bitis,
            @RezervasyonID = @RezervasyonID;

        UPDATE dbo.Rezervasyonlar
        SET Durum = N'Kiralamaya Dönüştü'
        WHERE RezervasyonID = @RezervasyonID;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH;
END;
GO

-- 2.11 Rapor: en cok kiralayan musteriler (gercek harcama tutari ile)
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokKiralayanMusteriler
    @TopN INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@TopN)
        m.MusteriID,
        m.AdSoyad,
        COUNT(CASE WHEN k.KiralamaID IS NOT NULL AND ISNULL(k.Durum, N'') <> N'İptal' THEN 1 END) AS KiralamaAdedi,
        ISNULL(SUM(CASE WHEN ISNULL(k.Durum, N'') <> N'İptal' THEN ISNULL(k.ToplamTutar, 0) ELSE 0 END), 0) AS ToplamHarcama
    FROM dbo.Musteriler AS m
    LEFT JOIN dbo.Kiralamalar AS k
        ON k.MusteriID = m.MusteriID
    GROUP BY
        m.MusteriID,
        m.AdSoyad
    ORDER BY
        KiralamaAdedi DESC,
        ToplamHarcama DESC;
END;
GO

-- 2.12 Rapor: en pahali araclar (iptal kiralamalar sayilmaz)
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnPahaliAraclar
    @TopN INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@TopN)
        a.AracID,
        a.Plaka,
        a.Durum,
        a.GunlukUcret,
        COUNT(CASE WHEN k.KiralamaID IS NOT NULL AND ISNULL(k.Durum, N'') <> N'İptal' THEN 1 END) AS KiralamaSayisi,
        ISNULL(SUM(CASE WHEN ISNULL(k.Durum, N'') <> N'İptal' THEN ISNULL(k.ToplamTutar, 0) ELSE 0 END), 0) AS ToplamCiro
    FROM dbo.Araclar AS a
    LEFT JOIN dbo.Kiralamalar AS k ON k.AracID = a.AracID
    GROUP BY a.AracID, a.Plaka, a.Durum, a.GunlukUcret
    ORDER BY a.GunlukUcret DESC, ToplamCiro DESC;
END;
GO

/* ============================================================================
   3) TETIKLEYICILER
   ============================================================================ */

-- 3.1 Bakim kaydi eklenince: aktif kiralamasi olan arac bakima alinamaz; aksi halde N'Bakımda'
CREATE OR ALTER TRIGGER dbo.trg_Bakim_AfterInsert
ON dbo.BakimKayitlari
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.Kiralamalar AS k
            ON k.AracID = i.AracID
           AND ISNULL(k.Durum, N'Aktif') = N'Aktif'
        WHERE i.TamamlandiMi = 0
    )
        THROW 50061, N'Aktif kiralaması olan araç bakıma alınamaz.', 1;

    UPDATE a
    SET a.Durum = N'Bakımda'
    FROM dbo.Araclar a
    INNER JOIN inserted i ON a.AracID = i.AracID
    WHERE i.TamamlandiMi = 0;
END;
GO

-- 3.2 Bakim tamamlaninca: acik bakim kaydi ve aktif kiralama kalmadiysa arac N'Müsait'
CREATE OR ALTER TRIGGER dbo.trg_Bakim_AfterUpdate
ON dbo.BakimKayitlari
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE a
    SET a.Durum = N'Müsait'
    FROM dbo.Araclar a
    INNER JOIN inserted i ON a.AracID = i.AracID
    INNER JOIN deleted d ON i.BakimID = d.BakimID
    WHERE d.TamamlandiMi = 0
      AND i.TamamlandiMi = 1
      AND a.Durum = N'Bakımda'
      AND NOT EXISTS (
          SELECT 1 FROM dbo.BakimKayitlari AS b
          WHERE b.AracID = a.AracID AND b.TamamlandiMi = 0
      )
      AND NOT EXISTS (
          SELECT 1 FROM dbo.Kiralamalar AS k
          WHERE k.AracID = a.AracID AND ISNULL(k.Durum, N'Aktif') = N'Aktif'
      );
END;
GO

-- 3.3 Kiralama eklenince: bakimdaki arac kiralanamaz; aktif kiralama araci N'Kirada' yapar
CREATE OR ALTER TRIGGER dbo.trg_Kiralamalar_AfterInsert
ON dbo.Kiralamalar
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.Araclar AS a ON a.AracID = i.AracID
        WHERE i.Durum = N'Aktif' AND a.Durum = N'Bakımda'
    )
        THROW 50007, N'Araç şu anda bakımda, kiralanamaz.', 1;

    UPDATE a
    SET a.Durum = N'Kirada'
    FROM dbo.Araclar a
    INNER JOIN inserted i ON a.AracID = i.AracID
    WHERE i.Durum = N'Aktif';
END;
GO

/* ============================================================================
   4) GORUNUMLER
   ============================================================================ */

-- 4.1 Sube arac ozeti: ASCII ('Musait', 'Bakimda') literalleri kanonik degerlerle degistirildi
CREATE OR ALTER VIEW dbo.vw_SubeAracOzeti
AS
SELECT
    s.SubeID,
    s.SubeAdi,
    s.Sehir,
    COUNT(a.AracID) AS ToplamArac,
    SUM(CASE WHEN a.Durum = N'Müsait'  THEN 1 ELSE 0 END) AS MusaitArac,
    SUM(CASE WHEN a.Durum = N'Kirada'  THEN 1 ELSE 0 END) AS KiradaArac,
    SUM(CASE WHEN a.Durum = N'Bakımda' THEN 1 ELSE 0 END) AS BakimdaArac
FROM dbo.Subeler s
LEFT JOIN dbo.Araclar a ON s.SubeID = a.SubeID
GROUP BY s.SubeID, s.SubeAdi, s.Sehir;
GO

-- 4.2 Sube performansi: LEFT JOIN nedeniyle kiralamasi olmayan subede NULL durumun
--     'Aktif' gibi sayilmasini engelle (k.KiralamaID IS NOT NULL).
CREATE OR ALTER VIEW dbo.vw_SubePerformans
AS
SELECT
    s.SubeID,
    s.SubeAdi,
    COUNT(k.KiralamaID) AS ToplamKiralama,
    SUM(CASE WHEN k.KiralamaID IS NOT NULL
              AND ISNULL(k.Durum, N'Aktif') NOT IN (N'Tamamlandı', N'İptal')
             THEN 1 ELSE 0 END) AS AktifKiralama,
    ISNULL(SUM(CASE WHEN k.Durum = N'Tamamlandı' THEN k.ToplamTutar ELSE 0 END), 0) AS TamamlananCiro
FROM dbo.Subeler AS s
LEFT JOIN dbo.Kiralamalar AS k ON k.AlisSubeID = s.SubeID
GROUP BY s.SubeID, s.SubeAdi;
GO

/* ============================================================================
   5) VERI TUTARLILIGI
   ============================================================================ */

-- 5.1 Ayni araca ait birden fazla aktif kiralama varsa en guncel kayit kalir,
--     digerleri N'İptal' yapilir. (Tetikleyici denetim kaydini KiralamaLog'a yazar.)
;WITH SonAktif AS (
    SELECT KiralamaID,
           ROW_NUMBER() OVER (PARTITION BY AracID ORDER BY KiralamaID DESC) AS Rn
    FROM dbo.Kiralamalar
    WHERE Durum = N'Aktif'
)
UPDATE k
SET k.Durum = N'İptal'
FROM dbo.Kiralamalar AS k
INNER JOIN SonAktif AS s ON s.KiralamaID = k.KiralamaID
WHERE s.Rn > 1;
GO

-- 5.2 Iptal edilen mükerrer kayitlara bagli kalmis odeme ve ek hizmetleri,
--     hayatta kalan aktif kayda tasi; odeme tutarini kiralama tutariyla esitle.
DECLARE @AktifKiralamaID INT = (
    SELECT TOP 1 KiralamaID
    FROM dbo.Kiralamalar
    WHERE AracID = 1 AND Durum = N'Aktif'
    ORDER BY KiralamaID DESC
);

IF @AktifKiralamaID IS NOT NULL
BEGIN
    UPDATE o
    SET o.KiralamaID = @AktifKiralamaID,
        o.Tutar = k.ToplamTutar,
        o.OdemeTarihi = CAST(k.BaslangicTarihi AS DATETIME) + CAST('10:00:00' AS DATETIME)
    FROM dbo.Odemeler AS o
    INNER JOIN dbo.Kiralamalar AS k ON k.KiralamaID = @AktifKiralamaID
    WHERE o.KiralamaID IN (
              SELECT KiralamaID FROM dbo.Kiralamalar
              WHERE AracID = 1 AND Durum = N'İptal' AND KiralamaID IN (2, 6)
          )
      AND o.Tutar <> k.ToplamTutar;

    UPDATE keh
    SET keh.KiralamaID = @AktifKiralamaID
    FROM dbo.KiralamaEkHizmetleri AS keh
    WHERE keh.KiralamaID IN (
              SELECT KiralamaID FROM dbo.Kiralamalar
              WHERE AracID = 1 AND Durum = N'İptal' AND KiralamaID IN (2, 6)
          );
END
GO

-- 5.3 Gecmis tarihli bakim kayitlari artik "tamamlanmadi" gorunmesin.
UPDATE dbo.BakimKayitlari
SET TamamlandiMi = 1
WHERE TamamlandiMi = 0
  AND BakimTarihi < CAST(GETDATE() AS DATE);
GO

-- 5.4 Gecmis arac durum loglarindaki ASCII degerleri kanonik degerlere cevir.
UPDATE dbo.AracDurumLoglari
SET EskiDurum = CASE EskiDurum
                    WHEN N'Musait'      THEN N'Müsait'
                    WHEN N'Bakimda'     THEN N'Bakımda'
                    WHEN N'Tamamlandi'  THEN N'Tamamlandı'
                    WHEN N'Iptal'       THEN N'İptal'
                    ELSE EskiDurum
                END,
    YeniDurum = CASE YeniDurum
                    WHEN N'Musait'      THEN N'Müsait'
                    WHEN N'Bakimda'     THEN N'Bakımda'
                    WHEN N'Tamamlandi'  THEN N'Tamamlandı'
                    WHEN N'Iptal'       THEN N'İptal'
                    ELSE YeniDurum
                END
WHERE EskiDurum IN (N'Musait', N'Bakimda', N'Tamamlandi', N'Iptal')
   OR YeniDurum IN (N'Musait', N'Bakimda', N'Tamamlandi', N'Iptal');
GO

-- 5.5 Aktif kiralamasi olan araclarin durumu N'Kirada' olsun.
UPDATE a
SET a.Durum = N'Kirada'
FROM dbo.Araclar AS a
WHERE EXISTS (
          SELECT 1 FROM dbo.Kiralamalar AS k
          WHERE k.AracID = a.AracID AND k.Durum = N'Aktif'
      )
  AND a.Durum <> N'Kirada';
GO
