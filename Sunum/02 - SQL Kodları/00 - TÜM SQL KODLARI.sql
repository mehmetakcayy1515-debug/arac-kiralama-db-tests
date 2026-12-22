/* ============================================================================
   AracKiralama14DB - TÜM SQL KODLARI (TEK DOSYA)
   ----------------------------------------------------------------------------
   Bu dosya üç bölümden oluşur:

     1) VERİTABANI ŞEMASI VE NESNELERİ
        Tablolar, kısıtlar, indexler, görünümler, saklı yordamlar ve
        tetikleyiciler (canlı AracKiralama14DB'den üretilmiştir).

     2) VERİTABANI TUTARLILIK DÜZELTMELERİ  (SQL_Duzeltmeler.sql)
        Kanonik Türkçe durum değerleri, CHECK kısıtları, 12 saklı yordam,
        3 tetikleyici, 2 görünüm ve veri temizliği (idempotent).

     3) ÇAKIŞMA TESTİ  (SQLQuery1.sql)
        3 adımlı doğrulama; beklenen sonuç: Hata 50002.

   Kullanım: SSMS'te bu dosyayı açıp F5 ile çalıştırın (AracKiralama14DB).
   Not: 1. bölüm mevcut tabloları ve verileri SİLMEZ; yordam, görünüm ve
        tetikleyicileri CREATE OR ALTER ile günceller. 2. bölüm idempotenttir,
        3. bölüm veri değiştirmez. Dosya güvenle tekrar çalıştırılabilir.
   ============================================================================ */

/* ############################################################################
   BÖLÜM 1 / 3  -  VERİTABANI ŞEMASI VE NESNELERİ
   ############################################################################ */

IF DB_ID(N'AracKiralama14DB') IS NULL
BEGIN
    CREATE DATABASE AracKiralama14DB;
END
GO

USE AracKiralama14DB;
GO

/* ============================================================================
   1) TABLOLAR
   ============================================================================ */

IF OBJECT_ID(N'dbo.AracDurumLoglari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[AracDurumLoglari] (
        [LogID] int IDENTITY(1, 1) NOT NULL,
        [AracID] int NOT NULL,
        [EskiDurum] nvarchar(20) NULL,
        [YeniDurum] nvarchar(20) NOT NULL,
        [DegisimTarihi] datetime2 NOT NULL CONSTRAINT [DF__AracDurum__Degis__2180FB33] DEFAULT (sysdatetime()),
        CONSTRAINT [PK__AracDuru__5E5499A8D222C48C] PRIMARY KEY CLUSTERED ([LogID] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.AracKategorileri', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[AracKategorileri] (
        [KategoriID] int IDENTITY(1, 1) NOT NULL,
        [KategoriAdi] nvarchar(50) NOT NULL,
        CONSTRAINT [PK__AracKate__1782CC92DA1AE2AF] PRIMARY KEY CLUSTERED ([KategoriID] ASC),
        CONSTRAINT [UQ__AracKate__110FF79E27425651] UNIQUE NONCLUSTERED ([KategoriAdi] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.Araclar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Araclar] (
        [AracID] int IDENTITY(1, 1) NOT NULL,
        [ModelID] int NOT NULL,
        [SubeID] int NOT NULL,
        [Plaka] nvarchar(20) NOT NULL,
        [ModelYili] int NOT NULL,
        [GunlukUcret] decimal(10, 2) NOT NULL,
        [Kilometre] int NOT NULL CONSTRAINT [DF__Araclar__Kilomet__619B8048] DEFAULT ((0)),
        [Durum] nvarchar(20) NOT NULL CONSTRAINT [DF_Araclar_Durum] DEFAULT (N'Müsait'),
        CONSTRAINT [PK__Araclar__1E09A830874518C7] PRIMARY KEY CLUSTERED ([AracID] ASC),
        CONSTRAINT [UQ__Araclar__830E30F7E1A87A91] UNIQUE NONCLUSTERED ([Plaka] ASC),
        CONSTRAINT [CK__Araclar__GunlukU__60A75C0F] CHECK ([GunlukUcret]>(0)),
        CONSTRAINT [CK_Araclar_Durum] CHECK ([Durum]=N'Bakımda' OR [Durum]=N'Kirada' OR [Durum]=N'Müsait')
    );
END
GO

IF OBJECT_ID(N'dbo.AracMarkalari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[AracMarkalari] (
        [MarkaID] int IDENTITY(1, 1) NOT NULL,
        [MarkaAdi] nvarchar(50) NOT NULL,
        CONSTRAINT [PK__AracMark__38C03DC45B8880F0] PRIMARY KEY CLUSTERED ([MarkaID] ASC),
        CONSTRAINT [UQ__AracMark__16F7A96B8A055213] UNIQUE NONCLUSTERED ([MarkaAdi] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.AracModelleri', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[AracModelleri] (
        [ModelID] int IDENTITY(1, 1) NOT NULL,
        [MarkaID] int NOT NULL,
        [KategoriID] int NOT NULL,
        [ModelAdi] nvarchar(60) NOT NULL,
        [YakitTipi] nvarchar(20) NOT NULL,
        [VitesTipi] nvarchar(20) NOT NULL,
        CONSTRAINT [PK__AracMode__E8D7A1CCEDB77233] PRIMARY KEY CLUSTERED ([ModelID] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.BakimKayitlari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[BakimKayitlari] (
        [BakimID] int IDENTITY(1, 1) NOT NULL,
        [AracID] int NOT NULL,
        [BakimTarihi] date NOT NULL CONSTRAINT [DF__BakimKayi__Bakim__09A971A2] DEFAULT (getdate()),
        [Aciklama] nvarchar(250) NOT NULL,
        [Maliyet] decimal(10, 2) NOT NULL,
        [TamamlandiMi] bit NOT NULL CONSTRAINT [DF__BakimKayi__Tamam__0B91BA14] DEFAULT ((0)),
        CONSTRAINT [PK__BakimKay__7227287E0EEEF2BD] PRIMARY KEY CLUSTERED ([BakimID] ASC),
        CONSTRAINT [CK__BakimKayi__Maliy__0A9D95DB] CHECK ([Maliyet]>=(0))
    );
END
GO

IF OBJECT_ID(N'dbo.EkHizmetler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[EkHizmetler] (
        [EkHizmetID] int IDENTITY(1, 1) NOT NULL,
        [HizmetAdi] nvarchar(80) NOT NULL,
        [GunlukUcret] decimal(10, 2) NOT NULL,
        CONSTRAINT [PK__EkHizmet__357675E07F1DE86A] PRIMARY KEY CLUSTERED ([EkHizmetID] ASC),
        CONSTRAINT [UQ__EkHizmet__51FD611078BA5566] UNIQUE NONCLUSTERED ([HizmetAdi] ASC),
        CONSTRAINT [CK__EkHizmetl__Gunlu__6D0D32F4] CHECK ([GunlukUcret]>=(0))
    );
END
GO

IF OBJECT_ID(N'dbo.KiralamaEkHizmetleri', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[KiralamaEkHizmetleri] (
        [KiralamaEkHizmetID] int IDENTITY(1, 1) NOT NULL,
        [KiralamaID] int NOT NULL,
        [EkHizmetID] int NOT NULL,
        [Adet] int NOT NULL CONSTRAINT [DF__KiralamaEk__Adet__7E37BEF6] DEFAULT ((1)),
        CONSTRAINT [PK__Kiralama__8D3E0D8965CFF88C] PRIMARY KEY CLUSTERED ([KiralamaEkHizmetID] ASC),
        CONSTRAINT [UQ_Kiralama_EkHizmet] UNIQUE NONCLUSTERED ([KiralamaID] ASC, [EkHizmetID] ASC),
        CONSTRAINT [CK__KiralamaEk__Adet__7F2BE32F] CHECK ([Adet]>(0))
    );
END
GO

IF OBJECT_ID(N'dbo.Kiralamalar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Kiralamalar] (
        [KiralamaID] int IDENTITY(1, 1) NOT NULL,
        [MusteriID] int NULL,
        [KurumsalMusteriID] int NULL,
        [AracID] int NOT NULL,
        [PersonelID] int NOT NULL,
        [SigortaID] int NULL,
        [AlisSubeID] int NOT NULL,
        [TeslimSubeID] int NOT NULL,
        [BaslangicTarihi] date NOT NULL,
        [BitisTarihi] date NOT NULL,
        [ToplamTutar] decimal(10, 2) NOT NULL CONSTRAINT [DF__Kiralamal__Topla__6FE99F9F] DEFAULT ((0)),
        [Durum] nvarchar(20) NOT NULL CONSTRAINT [DF__Kiralamal__Durum__70DDC3D8] DEFAULT ('Aktif'),
        [OdemeTipi] nvarchar(20) NOT NULL CONSTRAINT [DF_Kiralamalar_OdemeTipi] DEFAULT (N'Nakit'),
        CONSTRAINT [PK__Kiralama__5EFEA0B823516144] PRIMARY KEY CLUSTERED ([KiralamaID] ASC),
        CONSTRAINT [CK_Kiralamalar_Durum] CHECK ([Durum]=N'İptal' OR [Durum]=N'Tamamlandı' OR [Durum]=N'Aktif')
    );
END
GO

IF OBJECT_ID(N'dbo.KiralamaLog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[KiralamaLog] (
        [LogID] int IDENTITY(1, 1) NOT NULL,
        [KiralamaID] int NOT NULL,
        [AracID] int NOT NULL,
        [IslemTipi] nvarchar(40) NOT NULL,
        [Aciklama] nvarchar(250) NULL,
        [IslemTarihi] datetime2 NOT NULL CONSTRAINT [DF__KiralamaL__Islem__4A8310C6] DEFAULT (sysdatetime()),
        [KullaniciAdi] nvarchar(128) NOT NULL CONSTRAINT [DF_KiralamaLog_Kullanici] DEFAULT (suser_sname()),
        CONSTRAINT [PK__Kiralama__5E5499A8E444B8BF] PRIMARY KEY CLUSTERED ([LogID] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.KurumsalMusteriler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[KurumsalMusteriler] (
        [KurumsalMusteriID] int IDENTITY(1, 1) NOT NULL,
        [FirmaAdi] nvarchar(150) NOT NULL,
        [VergiNo] varchar(20) NOT NULL,
        [YetkiliAdSoyad] nvarchar(100) NOT NULL,
        [Telefon] nvarchar(20) NOT NULL,
        [Eposta] nvarchar(100) NOT NULL,
        CONSTRAINT [PK__Kurumsal__67A8F085924C2539] PRIMARY KEY CLUSTERED ([KurumsalMusteriID] ASC),
        CONSTRAINT [UQ_Kurumsal_VergiNo] UNIQUE NONCLUSTERED ([VergiNo] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.Musteriler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Musteriler] (
        [MusteriID] int IDENTITY(1, 1) NOT NULL,
        [AdSoyad] nvarchar(100) NOT NULL,
        [TC_Kimlik] nvarchar(11) NOT NULL,
        [EhliyetNo] nvarchar(30) NOT NULL,
        [Telefon] nvarchar(20) NOT NULL,
        [Eposta] nvarchar(100) NOT NULL,
        CONSTRAINT [PK__Musteril__726244712F0B3F6A] PRIMARY KEY CLUSTERED ([MusteriID] ASC),
        CONSTRAINT [UQ_Musteriler_TC_Kimlik] UNIQUE NONCLUSTERED ([TC_Kimlik] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.Odemeler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Odemeler] (
        [OdemeID] int IDENTITY(1, 1) NOT NULL,
        [KiralamaID] int NOT NULL,
        [Tutar] decimal(10, 2) NOT NULL,
        [OdemeTipi] nvarchar(30) NOT NULL,
        [OdemeTarihi] datetime NOT NULL CONSTRAINT [DF__Odemeler__OdemeT__05D8E0BE] DEFAULT (getdate()),
        CONSTRAINT [PK__Odemeler__B11B66ADD9F0DF99] PRIMARY KEY CLUSTERED ([OdemeID] ASC),
        CONSTRAINT [CK__Odemeler__OdemeT__04E4BC85] CHECK ([OdemeTipi]='Havale' OR [OdemeTipi]='KrediKarti' OR [OdemeTipi]='Nakit'),
        CONSTRAINT [CK__Odemeler__Tutar__03F0984C] CHECK ([Tutar]>(0))
    );
END
GO

IF OBJECT_ID(N'dbo.Personel', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Personel] (
        [PersonelID] int IDENTITY(1, 1) NOT NULL,
        [SubeID] int NOT NULL,
        [AdSoyad] nvarchar(100) NOT NULL,
        [Gorev] nvarchar(50) NOT NULL,
        [Telefon] nvarchar(20) NOT NULL,
        [AktifMi] bit NOT NULL CONSTRAINT [DF__Personel__AktifM__123EB7A3] DEFAULT ((1)),
        CONSTRAINT [PK__Personel__0F0C575127B7EFBF] PRIMARY KEY CLUSTERED ([PersonelID] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.Rezervasyonlar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Rezervasyonlar] (
        [RezervasyonID] int IDENTITY(1, 1) NOT NULL,
        [MusteriID] int NOT NULL,
        [AracID] int NOT NULL,
        [SubeID] int NOT NULL,
        [BaslangicTarihi] date NOT NULL,
        [BitisTarihi] date NOT NULL,
        [Durum] nvarchar(30) NOT NULL CONSTRAINT [DF__Rezervasy__Durum__3D2915A8] DEFAULT (N'Beklemede'),
        [TahminiTutar] decimal(18, 2) NOT NULL CONSTRAINT [DF__Rezervasy__Tahmi__3E1D39E1] DEFAULT ((0)),
        [OlusturmaTarihi] datetime2 NOT NULL CONSTRAINT [DF__Rezervasy__Olust__3F115E1A] DEFAULT (sysdatetime()),
        CONSTRAINT [PK__Rezervas__CD4DF97805CCCBD0] PRIMARY KEY CLUSTERED ([RezervasyonID] ASC),
        CONSTRAINT [CK_Rezervasyonlar_Durum] CHECK ([Durum]=N'Kiralamaya Dönüştü' OR [Durum]=N'İptal' OR [Durum]=N'Onaylandı' OR [Durum]=N'Beklemede'),
        CONSTRAINT [CK_Rezervasyonlar_Tarih] CHECK ([BitisTarihi]>=[BaslangicTarihi])
    );
END
GO

IF OBJECT_ID(N'dbo.SigortaPaketleri', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[SigortaPaketleri] (
        [SigortaID] int IDENTITY(1, 1) NOT NULL,
        [PaketAdi] nvarchar(80) NOT NULL,
        [GunlukUcret] decimal(10, 2) NOT NULL,
        [Aciklama] nvarchar(250) NULL,
        CONSTRAINT [PK__SigortaP__AAA54509FDAD40D2] PRIMARY KEY CLUSTERED ([SigortaID] ASC),
        CONSTRAINT [UQ__SigortaP__ACB4C0DF4240A00E] UNIQUE NONCLUSTERED ([PaketAdi] ASC),
        CONSTRAINT [CK__SigortaPa__Gunlu__693CA210] CHECK ([GunlukUcret]>=(0))
    );
END
GO

IF OBJECT_ID(N'dbo.Subeler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Subeler] (
        [SubeID] int IDENTITY(1, 1) NOT NULL,
        [SubeAdi] nvarchar(100) NOT NULL,
        [Sehir] nvarchar(50) NOT NULL,
        [Adres] nvarchar(250) NOT NULL,
        [Telefon] nvarchar(20) NOT NULL,
        CONSTRAINT [PK__Subeler__C3041019C4C68C85] PRIMARY KEY CLUSTERED ([SubeID] ASC)
    );
END
GO

/* ============================================================================
   2) FOREIGN KEY KISITLARI
   ============================================================================ */

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_AracDurumLoglari_Araclar' AND parent_object_id = OBJECT_ID(N'dbo.AracDurumLoglari'))
BEGIN
    ALTER TABLE dbo.[AracDurumLoglari] WITH CHECK ADD CONSTRAINT [FK_AracDurumLoglari_Araclar] FOREIGN KEY ([AracID]) REFERENCES dbo.[Araclar] ([AracID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Araclar_Subeler' AND parent_object_id = OBJECT_ID(N'dbo.Araclar'))
BEGIN
    ALTER TABLE dbo.[Araclar] WITH CHECK ADD CONSTRAINT [FK_Araclar_Subeler] FOREIGN KEY ([SubeID]) REFERENCES dbo.[Subeler] ([SubeID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Araclar_Modeller' AND parent_object_id = OBJECT_ID(N'dbo.Araclar'))
BEGIN
    ALTER TABLE dbo.[Araclar] WITH CHECK ADD CONSTRAINT [FK_Araclar_Modeller] FOREIGN KEY ([ModelID]) REFERENCES dbo.[AracModelleri] ([ModelID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Modeller_Markalar' AND parent_object_id = OBJECT_ID(N'dbo.AracModelleri'))
BEGIN
    ALTER TABLE dbo.[AracModelleri] WITH CHECK ADD CONSTRAINT [FK_Modeller_Markalar] FOREIGN KEY ([MarkaID]) REFERENCES dbo.[AracMarkalari] ([MarkaID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Modeller_Kategoriler' AND parent_object_id = OBJECT_ID(N'dbo.AracModelleri'))
BEGIN
    ALTER TABLE dbo.[AracModelleri] WITH CHECK ADD CONSTRAINT [FK_Modeller_Kategoriler] FOREIGN KEY ([KategoriID]) REFERENCES dbo.[AracKategorileri] ([KategoriID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Bakim_Araclar' AND parent_object_id = OBJECT_ID(N'dbo.BakimKayitlari'))
BEGIN
    ALTER TABLE dbo.[BakimKayitlari] WITH CHECK ADD CONSTRAINT [FK_Bakim_Araclar] FOREIGN KEY ([AracID]) REFERENCES dbo.[Araclar] ([AracID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_KEH_Kiralamalar' AND parent_object_id = OBJECT_ID(N'dbo.KiralamaEkHizmetleri'))
BEGIN
    ALTER TABLE dbo.[KiralamaEkHizmetleri] WITH CHECK ADD CONSTRAINT [FK_KEH_Kiralamalar] FOREIGN KEY ([KiralamaID]) REFERENCES dbo.[Kiralamalar] ([KiralamaID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_KEH_EkHizmetler' AND parent_object_id = OBJECT_ID(N'dbo.KiralamaEkHizmetleri'))
BEGIN
    ALTER TABLE dbo.[KiralamaEkHizmetleri] WITH CHECK ADD CONSTRAINT [FK_KEH_EkHizmetler] FOREIGN KEY ([EkHizmetID]) REFERENCES dbo.[EkHizmetler] ([EkHizmetID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Kiralamalar_Personel' AND parent_object_id = OBJECT_ID(N'dbo.Kiralamalar'))
BEGIN
    ALTER TABLE dbo.[Kiralamalar] WITH CHECK ADD CONSTRAINT [FK_Kiralamalar_Personel] FOREIGN KEY ([PersonelID]) REFERENCES dbo.[Personel] ([PersonelID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Kiralamalar_Sigorta' AND parent_object_id = OBJECT_ID(N'dbo.Kiralamalar'))
BEGIN
    ALTER TABLE dbo.[Kiralamalar] WITH CHECK ADD CONSTRAINT [FK_Kiralamalar_Sigorta] FOREIGN KEY ([SigortaID]) REFERENCES dbo.[SigortaPaketleri] ([SigortaID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Kiralamalar_TeslimSube' AND parent_object_id = OBJECT_ID(N'dbo.Kiralamalar'))
BEGIN
    ALTER TABLE dbo.[Kiralamalar] WITH CHECK ADD CONSTRAINT [FK_Kiralamalar_TeslimSube] FOREIGN KEY ([TeslimSubeID]) REFERENCES dbo.[Subeler] ([SubeID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Kiralamalar_Musteriler' AND parent_object_id = OBJECT_ID(N'dbo.Kiralamalar'))
BEGIN
    ALTER TABLE dbo.[Kiralamalar] WITH CHECK ADD CONSTRAINT [FK_Kiralamalar_Musteriler] FOREIGN KEY ([MusteriID]) REFERENCES dbo.[Musteriler] ([MusteriID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Kiralamalar_AlisSube' AND parent_object_id = OBJECT_ID(N'dbo.Kiralamalar'))
BEGIN
    ALTER TABLE dbo.[Kiralamalar] WITH CHECK ADD CONSTRAINT [FK_Kiralamalar_AlisSube] FOREIGN KEY ([AlisSubeID]) REFERENCES dbo.[Subeler] ([SubeID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Kiralamalar_Araclar' AND parent_object_id = OBJECT_ID(N'dbo.Kiralamalar'))
BEGIN
    ALTER TABLE dbo.[Kiralamalar] WITH CHECK ADD CONSTRAINT [FK_Kiralamalar_Araclar] FOREIGN KEY ([AracID]) REFERENCES dbo.[Araclar] ([AracID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Kiralamalar_Kurumsal' AND parent_object_id = OBJECT_ID(N'dbo.Kiralamalar'))
BEGIN
    ALTER TABLE dbo.[Kiralamalar] WITH CHECK ADD CONSTRAINT [FK_Kiralamalar_Kurumsal] FOREIGN KEY ([KurumsalMusteriID]) REFERENCES dbo.[KurumsalMusteriler] ([KurumsalMusteriID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Odemeler_Kiralamalar' AND parent_object_id = OBJECT_ID(N'dbo.Odemeler'))
BEGIN
    ALTER TABLE dbo.[Odemeler] WITH CHECK ADD CONSTRAINT [FK_Odemeler_Kiralamalar] FOREIGN KEY ([KiralamaID]) REFERENCES dbo.[Kiralamalar] ([KiralamaID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Personel_Subeler' AND parent_object_id = OBJECT_ID(N'dbo.Personel'))
BEGIN
    ALTER TABLE dbo.[Personel] WITH CHECK ADD CONSTRAINT [FK_Personel_Subeler] FOREIGN KEY ([SubeID]) REFERENCES dbo.[Subeler] ([SubeID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Rezervasyonlar_Subeler' AND parent_object_id = OBJECT_ID(N'dbo.Rezervasyonlar'))
BEGIN
    ALTER TABLE dbo.[Rezervasyonlar] WITH CHECK ADD CONSTRAINT [FK_Rezervasyonlar_Subeler] FOREIGN KEY ([SubeID]) REFERENCES dbo.[Subeler] ([SubeID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Rezervasyonlar_Musteriler' AND parent_object_id = OBJECT_ID(N'dbo.Rezervasyonlar'))
BEGIN
    ALTER TABLE dbo.[Rezervasyonlar] WITH CHECK ADD CONSTRAINT [FK_Rezervasyonlar_Musteriler] FOREIGN KEY ([MusteriID]) REFERENCES dbo.[Musteriler] ([MusteriID]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Rezervasyonlar_Araclar' AND parent_object_id = OBJECT_ID(N'dbo.Rezervasyonlar'))
BEGIN
    ALTER TABLE dbo.[Rezervasyonlar] WITH CHECK ADD CONSTRAINT [FK_Rezervasyonlar_Araclar] FOREIGN KEY ([AracID]) REFERENCES dbo.[Araclar] ([AracID]);
END
GO

/* ============================================================================
   3) INDEXLER
   ============================================================================ */

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Araclar_Durum_Ucret' AND object_id = OBJECT_ID(N'dbo.Araclar'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Araclar_Durum_Ucret] ON dbo.[Araclar] ([Durum] ASC, [GunlukUcret] DESC);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Araclar_Durum_GunlukUcret' AND object_id = OBJECT_ID(N'dbo.Araclar'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Araclar_Durum_GunlukUcret] ON dbo.[Araclar] ([Durum] ASC, [GunlukUcret] DESC) INCLUDE ([Plaka]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Kiralamalar_MusteriID_Durum' AND object_id = OBJECT_ID(N'dbo.Kiralamalar'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Kiralamalar_MusteriID_Durum] ON dbo.[Kiralamalar] ([MusteriID] ASC, [Durum] ASC) INCLUDE ([ToplamTutar], [BaslangicTarihi], [BitisTarihi]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Kiralamalar_Tarih' AND object_id = OBJECT_ID(N'dbo.Kiralamalar'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Kiralamalar_Tarih] ON dbo.[Kiralamalar] ([BaslangicTarihi] ASC, [BitisTarihi] ASC, [Durum] ASC);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Kiralamalar_AracID_Durum_Bitis' AND object_id = OBJECT_ID(N'dbo.Kiralamalar'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Kiralamalar_AracID_Durum_Bitis] ON dbo.[Kiralamalar] ([AracID] ASC, [Durum] ASC, [BitisTarihi] ASC) INCLUDE ([ToplamTutar], [OdemeTipi]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Kiralamalar_AracTarih' AND object_id = OBJECT_ID(N'dbo.Kiralamalar'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Kiralamalar_AracTarih] ON dbo.[Kiralamalar] ([AracID] ASC, [Durum] ASC, [BaslangicTarihi] ASC, [BitisTarihi] ASC);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Odemeler_Kiralama' AND object_id = OBJECT_ID(N'dbo.Odemeler'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Odemeler_Kiralama] ON dbo.[Odemeler] ([KiralamaID] ASC, [OdemeTarihi] ASC);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Rezervasyonlar_AracTarih' AND object_id = OBJECT_ID(N'dbo.Rezervasyonlar'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Rezervasyonlar_AracTarih] ON dbo.[Rezervasyonlar] ([AracID] ASC, [Durum] ASC, [BaslangicTarihi] ASC, [BitisTarihi] ASC);
END
GO

/* ============================================================================
   4) GORUNUMLER (VIEW)
   ============================================================================ */

/* --- VIEW: vw_AktifKiralamalar --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_AktifKiralamalar
AS
SELECT
    k.KiralamaID,
    a.Plaka,
    mk.MarkaAdi,
    md.ModelAdi,
    COALESCE(m.AdSoyad, km.FirmaAdi) AS MusteriAdi,
    s.SubeAdi AS AlisSubesi,
    k.BaslangicTarihi,
    k.BitisTarihi,
    k.ToplamTutar,
    k.Durum
FROM dbo.Kiralamalar k
INNER JOIN dbo.Araclar a ON k.AracID = a.AracID
INNER JOIN dbo.AracModelleri md ON a.ModelID = md.ModelID
INNER JOIN dbo.AracMarkalari mk ON md.MarkaID = mk.MarkaID
INNER JOIN dbo.Subeler s ON k.AlisSubeID = s.SubeID
LEFT JOIN dbo.Musteriler m ON k.MusteriID = m.MusteriID
LEFT JOIN dbo.KurumsalMusteriler km ON k.KurumsalMusteriID = km.KurumsalMusteriID
WHERE k.Durum = 'Aktif';
GO

/* --- VIEW: vw_AracFiyatOzeti --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_AracFiyatOzeti
AS
SELECT
    N'En Pahalı Araç' AS OzetTipi,
    a.AracID,
    a.Plaka,
    md.ModelAdi,
    a.GunlukUcret,
    a.Durum
FROM dbo.Araclar a
INNER JOIN dbo.AracModelleri md ON md.ModelID = a.ModelID
WHERE a.GunlukUcret = (SELECT MAX(GunlukUcret) FROM dbo.Araclar)

UNION ALL

SELECT
    N'En Ucuz Araç' AS OzetTipi,
    a.AracID,
    a.Plaka,
    md.ModelAdi,
    a.GunlukUcret,
    a.Durum
FROM dbo.Araclar a
INNER JOIN dbo.AracModelleri md ON md.ModelID = a.ModelID
WHERE a.GunlukUcret = (SELECT MIN(GunlukUcret) FROM dbo.Araclar)

UNION ALL

SELECT
    N'Ortalama Günlük Ücret' AS OzetTipi,
    NULL AS AracID,
    N'-' AS Plaka,
    N'Tüm Filo (' + CAST(COUNT(*) AS NVARCHAR(10)) + N' Araç)' AS ModelAdi,
    CAST(AVG(GunlukUcret) AS DECIMAL(10, 2)) AS GunlukUcret,
    N'-' AS Durum
FROM dbo.Araclar;
GO

/* --- VIEW: vw_AracPerformansOzeti --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_AracPerformansOzeti
AS
SELECT
    a.AracID,
    a.Plaka,
    md.ModelAdi,
    a.GunlukUcret,
    a.Durum,
    ISNULL(k.KiralanmaSayisi, 0) AS KiralanmaSayisi,
    ISNULL(b.BakimSayisi, 0) AS BakimSayisi,
    ISNULL(b.ToplamBakimMaliyeti, 0) AS ToplamBakimMaliyeti
FROM dbo.Araclar a
INNER JOIN dbo.AracModelleri md ON md.ModelID = a.ModelID
LEFT JOIN (
    SELECT AracID, COUNT(*) AS KiralanmaSayisi
    FROM dbo.Kiralamalar
    GROUP BY AracID
) k ON k.AracID = a.AracID
LEFT JOIN (
    SELECT AracID, COUNT(*) AS BakimSayisi, SUM([Maliyet]) AS ToplamBakimMaliyeti
    FROM [dbo].[BakimKayitlari]
    GROUP BY AracID
) b ON b.AracID = a.AracID;
GO

/* --- VIEW: vw_AylikGelirOzeti --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_AylikGelirOzeti
AS
SELECT
    YEAR(BitisTarihi)  AS Yil,
    MONTH(BitisTarihi) AS Ay,
    COUNT(*)           AS TamamlananAdet,
    ISNULL(SUM(ToplamTutar), 0) AS ToplamCiro,
    ISNULL(AVG(ToplamTutar), 0) AS OrtalamaTutar
FROM dbo.Kiralamalar
WHERE Durum = N'Tamamlandı'
GROUP BY YEAR(BitisTarihi), MONTH(BitisTarihi);
GO

/* --- VIEW: vw_CiroOzeti --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
-- 3. Toplam tahsilat ve ödeme tipi özeti
CREATE OR ALTER VIEW dbo.vw_CiroOzeti
AS
SELECT
    OdemeTipi,
    COUNT(*) AS IslemSayisi,
    SUM(Tutar) AS ToplamTutar
FROM dbo.Odemeler
GROUP BY OdemeTipi;
GO

/* --- VIEW: vw_FiloDurumPanosu --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
/* =========================================================
   1. GÖRSEL DOLULUK / DURUM PANOSU (BAR + YÜZDE)
   ========================================================= */
CREATE OR ALTER VIEW dbo.vw_FiloDurumPanosu
AS
WITH Sayim AS (
    SELECT
        CASE
            WHEN Durum IN (N'Müsait', N'Kirada', N'Bakımda') THEN Durum
            ELSE N'Diğer'
        END AS DurumGrubu,
        COUNT(*) AS AracSayisi
    FROM dbo.Araclar
    GROUP BY CASE
        WHEN Durum IN (N'Müsait', N'Kirada', N'Bakımda') THEN Durum
        ELSE N'Diğer'
    END
),
Toplam AS (
    SELECT SUM(AracSayisi) AS ToplamArac FROM Sayim
)
SELECT
    s.DurumGrubu,
    s.AracSayisi,
    CAST(100.0 * s.AracSayisi / NULLIF(t.ToplamArac, 0) AS DECIMAL(5,1)) AS OranYuzde,
    REPLICATE(N'█', CAST(ROUND(20.0 * s.AracSayisi / NULLIF(t.ToplamArac, 0), 0) AS INT))
      + REPLICATE(N'░', 20 - CAST(ROUND(20.0 * s.AracSayisi / NULLIF(t.ToplamArac, 0), 0) AS INT)) AS DolulukBar
FROM Sayim AS s
CROSS JOIN Toplam AS t;
GO

/* --- VIEW: vw_FinansOzeti --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_FinansOzeti
AS
SELECT
    (SELECT ISNULL(SUM(ToplamTutar), 0) FROM dbo.Kiralamalar WHERE Durum = N'Tamamlandı') AS TamamlananKiralamaCirosu,
    (SELECT ISNULL(SUM(TahminiTutar), 0) FROM dbo.Rezervasyonlar WHERE Durum IN (N'Beklemede', N'Onaylandı')) AS BekleyenRezervasyonTutari,
    (SELECT COUNT(*) FROM dbo.Kiralamalar WHERE ISNULL(Durum, N'Aktif') NOT IN (N'Tamamlandı', N'İptal')) AS AktifKiralamaSayisi,
    (SELECT COUNT(*) FROM dbo.Rezervasyonlar WHERE Durum IN (N'Beklemede', N'Onaylandı')) AS AktifRezervasyonSayisi;
GO

/* --- VIEW: vw_GecikenKiralamalar --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_GecikenKiralamalar
AS
SELECT
    k.KiralamaID, k.AracID, a.Plaka, k.MusteriID,
    k.BaslangicTarihi, k.BitisTarihi,
    DATEDIFF(DAY, k.BitisTarihi, CAST(GETDATE() AS DATE)) AS GecikmeGunu,
    k.Durum
FROM dbo.Kiralamalar AS k
INNER JOIN dbo.Araclar AS a ON a.AracID = k.AracID
WHERE k.BitisTarihi < CAST(GETDATE() AS DATE)
  AND ISNULL(k.Durum, N'Aktif') NOT IN (N'Tamamlandı', N'İptal');
GO

/* --- VIEW: vw_GecikmisKiralamalar --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_GecikmisKiralamalar
AS
SELECT
    k.KiralamaID,
    a.Plaka,
    COALESCE(m.AdSoyad, km.FirmaAdi) AS MusteriAdi,
    k.BitisTarihi,
    DATEDIFF(DAY, k.BitisTarihi, CAST(GETDATE() AS DATE)) AS GecikmeGunu,
    k.ToplamTutar
FROM dbo.Kiralamalar k
INNER JOIN dbo.Araclar a ON k.AracID = a.AracID
LEFT JOIN dbo.Musteriler m ON k.MusteriID = m.MusteriID
LEFT JOIN dbo.KurumsalMusteriler km ON k.KurumsalMusteriID = km.KurumsalMusteriID
WHERE k.Durum = 'Aktif'
  AND k.BitisTarihi < CAST(GETDATE() AS DATE);
GO

/* --- VIEW: vw_GunlukOperasyonAkisi --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_GunlukOperasyonAkisi
AS
SELECT TOP 30
    N'[KİRALAMA]' AS Kaynak,
    k.KiralamaID AS KayitNo,
    a.Plaka,
    ISNULL(k.Durum, N'Aktif') AS Durum,
    k.BaslangicTarihi AS Tarih1,
    k.BitisTarihi AS Tarih2,
    ISNULL(k.ToplamTutar, 0) AS TutarTL
FROM dbo.Kiralamalar AS k
INNER JOIN dbo.Araclar AS a ON a.AracID = k.AracID

UNION ALL

SELECT TOP 30
    N'[REZERVASYON]' AS Kaynak,
    r.RezervasyonID AS KayitNo,
    a.Plaka,
    ISNULL(r.Durum, N'Beklemede') AS Durum,
    r.BaslangicTarihi AS Tarih1,
    r.BitisTarihi AS Tarih2,
    ISNULL(r.TahminiTutar, 0) AS TutarTL
FROM dbo.Rezervasyonlar AS r
INNER JOIN dbo.Araclar AS a ON a.AracID = r.AracID

UNION ALL

SELECT TOP 30
    N'[LOG]' AS Kaynak,
    l.LogID AS KayitNo,
    a.Plaka,
    ISNULL(l.IslemTipi, N'Kayıt') AS Durum,
    CAST(l.[IslemTarihi] AS DATE) AS Tarih1,
    CAST(l.[IslemTarihi] AS DATE) AS Tarih2,
    CAST(0 AS DECIMAL(18,2)) AS TutarTL
FROM dbo.KiralamaLog AS l
LEFT JOIN dbo.Araclar AS a ON a.AracID = l.AracID;
GO

/* --- VIEW: vw_KiralamaDetay --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_KiralamaDetay
AS
SELECT
    k.KiralamaID, k.MusteriID, a.AracID, a.Plaka,
    mk.MarkaAdi, md.ModelAdi,
    k.BaslangicTarihi, k.BitisTarihi, k.Durum, k.ToplamTutar
FROM dbo.Kiralamalar AS k
INNER JOIN dbo.Araclar AS a ON a.AracID = k.AracID
LEFT JOIN dbo.AracModelleri AS md ON md.ModelID = a.ModelID
LEFT JOIN dbo.AracMarkalari AS mk ON mk.MarkaID = md.MarkaID;
GO

/* --- VIEW: vw_MusaitAraclar --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
/* =========================================================
   3. VIEW'LAR (Form1.cs ile Birebir Uyumlu)
   ========================================================= */
CREATE OR ALTER VIEW dbo.vw_MusaitAraclar
AS
SELECT
    a.AracID, a.Plaka, mk.MarkaAdi, md.ModelAdi,
    md.VitesTipi, md.YakitTipi, a.ModelYili, a.GunlukUcret, a.Durum
FROM dbo.Araclar AS a
LEFT JOIN dbo.AracModelleri AS md ON md.ModelID = a.ModelID
LEFT JOIN dbo.AracMarkalari AS mk ON mk.MarkaID = md.MarkaID
WHERE ISNULL(a.Durum, N'Müsait') = N'Müsait';
GO

/* --- VIEW: vw_NetKarOzeti --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_NetKarOzeti
AS
WITH Gelir AS (
    SELECT ISNULL(SUM(ISNULL(ToplamTutar, 0)), 0) AS BrutCiro
    FROM dbo.Kiralamalar
    WHERE Durum = N'Tamamlandı'
),
Gider AS (
    SELECT
        g.BrutCiro,
        CAST(g.BrutCiro * 0.20 AS DECIMAL(18,2)) AS OdenenVergi,
        CAST(g.BrutCiro * 0.25 AS DECIMAL(18,2)) AS PersonelMaaslari
    FROM Gelir AS g
)
SELECT
    BrutCiro,
    OdenenVergi,
    PersonelMaaslari,
    (BrutCiro - OdenenVergi - PersonelMaaslari) AS NetKar
FROM Gider;
GO

/* --- VIEW: vw_OdemeTipiOzeti --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_OdemeTipiOzeti
AS
WITH Ozet AS (
    SELECT
        ISNULL(OdemeTipi, N'Nakit') AS OdemeTipi,
        COUNT(*) AS IslemAdedi,
        ISNULL(SUM(ISNULL(ToplamTutar, 0)), 0) AS ToplamTutar
    FROM dbo.Kiralamalar
    WHERE ISNULL(Durum, N'') <> N'İptal'
    GROUP BY ISNULL(OdemeTipi, N'Nakit')
),
Genel AS (
    SELECT ISNULL(SUM(ToplamTutar), 0) AS GenelCiro FROM Ozet
)
SELECT
    o.OdemeTipi,
    CASE WHEN o.OdemeTipi = N'Kart' THEN N'💳 Kart' ELSE N'💵 Nakit' END AS Etiket,
    o.IslemAdedi,
    o.ToplamTutar,
    CAST(CASE WHEN g.GenelCiro > 0 THEN 100.0 * o.ToplamTutar / g.GenelCiro ELSE 0 END AS DECIMAL(5,1)) AS CiroOraniYuzde
FROM Ozet AS o
CROSS JOIN Genel AS g;
GO

/* --- VIEW: vw_OperasyonRadar --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_OperasyonRadar
AS
WITH KiralamaRisk AS (
    SELECT
        k.KiralamaID,
        a.AracID,
        a.Plaka,
        ISNULL(k.Durum, N'Aktif') AS Durum,
        DATEDIFF(DAY, k.BitisTarihi, CAST(GETDATE() AS DATE)) AS GecikmeGun,
        ISNULL(k.ToplamTutar, 0) AS TutarTL
    FROM dbo.Kiralamalar AS k
    INNER JOIN dbo.Araclar AS a ON a.AracID = k.AracID
    WHERE ISNULL(k.Durum, N'Aktif') NOT IN (N'Tamamlandı', N'İptal')
),
Birlesik AS (
    SELECT
        N'Kiralama #' + CAST(KiralamaID AS NVARCHAR(20)) AS Kayit,
        Plaka,
        Durum,
        CASE
            WHEN GecikmeGun > 0 THEN N'🔴 GECİKMİŞ'
            WHEN GecikmeGun = 0 THEN N'🟡 BUGÜN İADE'
            WHEN GecikmeGun >= -1 THEN N'🔵 YARIN İADE'
            ELSE N'🟢 NORMAL'
        END AS Oncelik,
        CASE
            WHEN GecikmeGun > 0 THEN CAST(LEAST(100, 70 + GecikmeGun * 10) AS INT)
            WHEN GecikmeGun = 0 THEN 60
            WHEN GecikmeGun >= -1 THEN 40
            ELSE 15
        END AS RiskSkoru,
        CONCAT(
            Plaka, N' • ',
            CASE
                WHEN GecikmeGun > 0 THEN CONCAT(GecikmeGun, N' gün gecikti')
                WHEN GecikmeGun = 0 THEN N'Bugün teslim'
                ELSE CONCAT(ABS(GecikmeGun), N' gün kaldı')
            END,
            N' • ', FORMAT(TutarTL, N'N0'), N' TL'
        ) AS OzetSatir
    FROM KiralamaRisk

    UNION ALL

    SELECT
        N'Araç #' + CAST(AracID AS NVARCHAR(20)) AS Kayit,
        Plaka,
        Durum,
        N'🟡 SERVİS/BAKIM' AS Oncelik,
        55 AS RiskSkoru,
        CONCAT(Plaka, N' • Serviste • Günlük ', FORMAT(ISNULL(GunlukUcret, 0), N'N0'), N' TL') AS OzetSatir
    FROM dbo.Araclar
    WHERE Durum = N'Bakımda'
)
SELECT
    Oncelik,
    RiskSkoru,
    Kayit,
    Plaka,
    Durum,
    OzetSatir
FROM Birlesik;
GO

/* --- VIEW: vw_SubeAracOzeti --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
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

/* --- VIEW: vw_SubePerformans --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- VIEW: vw_SonSistemOzeti (diger gorunumlere bagli oldugu icin en sonda) --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
/* 2. Eksik / güncel kontrol view'lari */
CREATE OR ALTER VIEW dbo.vw_SonSistemOzeti
AS
SELECT
    (SELECT COUNT(*) FROM dbo.Araclar) AS ToplamArac,
    (SELECT COUNT(*) FROM dbo.vw_MusaitAraclar) AS MusaitArac,
    (SELECT COUNT(*) FROM dbo.Kiralamalar WHERE ISNULL(Durum, N'Aktif') NOT IN (N'Tamamlandı', N'İptal')) AS AktifKiralama,
    (SELECT COUNT(*) FROM dbo.vw_GecikenKiralamalar) AS GecikenKiralama,
    (SELECT ISNULL(SUM(ToplamTutar), 0) FROM dbo.Kiralamalar WHERE Durum = N'Tamamlandı') AS TamamlananCiro;
GO

/* ============================================================================
   5) SAKLI YORDAMLAR (STORED PROCEDURE)
   ============================================================================ */

/* --- PROCEDURE: sp_AracBakimDurumuDegistir --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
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

/* --- PROCEDURE: sp_AraclariListele --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
-- sp_AraclariListele'yi doğrudan dbo.AracMarkalari ile yeniden yaz
CREATE OR ALTER PROCEDURE dbo.sp_AraclariListele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.AracID,
        a.Plaka,
        mk.MarkaAdi,
        md.ModelAdi,
        md.VitesTipi,
        md.YakitTipi,
        a.ModelYili,
        a.GunlukUcret,
        a.Durum
    FROM dbo.Araclar AS a
    INNER JOIN dbo.AracModelleri AS md
        ON md.ModelID = a.ModelID
    LEFT JOIN dbo.AracMarkalari AS mk
        ON mk.MarkaID = md.MarkaID
    ORDER BY a.GunlukUcret DESC, a.AracID;
END;
GO

/* --- PROCEDURE: sp_AracListele --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
/* =========================================================
   3. OKUMA / LİSTELEME / KPI STORED PROCEDURE'LERİ
   (NOT: Form1.cs'te query yazmadan SP çağırmak için)
   ========================================================= */
CREATE OR ALTER PROCEDURE dbo.sp_AracListele
    @Arama NVARCHAR(100) = NULL,
    @SadeceMusait BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.AracID,
        a.Plaka,
        a.Durum,
        a.GunlukUcret
    FROM dbo.Araclar AS a
    WHERE (@SadeceMusait = 0 OR a.Durum = N'Müsait')
      AND (
            @Arama IS NULL
            OR LTRIM(RTRIM(@Arama)) = N''
            OR a.Plaka LIKE N'%' + @Arama + N'%'
            OR a.Durum LIKE N'%' + @Arama + N'%'
          )
    ORDER BY a.AracID DESC;
END;
GO

/* --- PROCEDURE: sp_BakimTamamla --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- PROCEDURE: sp_KiralamaEkle --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- PROCEDURE: sp_KiralamaListele --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_KiralamaListele
    @DurumFiltre NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        k.KiralamaID,
        a.Plaka,
        m.AdSoyad AS MusteriAdSoyad,
        m.Telefon,
        k.BaslangicTarihi,
        k.BitisTarihi,
        k.ToplamTutar,
        k.OdemeTipi,
        k.Durum
    FROM dbo.Kiralamalar AS k
    INNER JOIN dbo.Araclar AS a
        ON a.AracID = k.AracID
    INNER JOIN dbo.Musteriler AS m
        ON m.MusteriID = k.MusteriID
    WHERE (@DurumFiltre IS NULL OR k.Durum = @DurumFiltre)
    ORDER BY k.KiralamaID DESC;
END;
GO

/* --- PROCEDURE: sp_KiralamaOlustur --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- PROCEDURE: sp_KiralamaTamamla --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- PROCEDURE: sp_KiralamaUzati --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- PROCEDURE: sp_KpiOzetGetir --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- PROCEDURE: sp_MusteriEkle --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
-- 1. MÜŞTERİ EKLE (CREATE)
CREATE OR ALTER PROCEDURE dbo.sp_MusteriEkle
    @AdSoyad NVARCHAR(100),
    @TC_Kimlik VARCHAR(11),
    @EhliyetNo NVARCHAR(30),
    @Telefon NVARCHAR(20),
    @Eposta NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Musteriler (AdSoyad, TC_Kimlik, EhliyetNo, Telefon, Eposta)
    VALUES (@AdSoyad, @TC_Kimlik, @EhliyetNo, @Telefon, @Eposta);
END;
GO

/* --- PROCEDURE: sp_MusteriGuncelle --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
-- 3. MÜŞTERİ GÜNCELLE (UPDATE)
CREATE OR ALTER PROCEDURE dbo.sp_MusteriGuncelle
    @MusteriID INT,
    @Telefon NVARCHAR(20),
    @Eposta NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Musteriler
    SET Telefon = @Telefon, Eposta = @Eposta
    WHERE MusteriID = @MusteriID;
END;
GO

/* --- PROCEDURE: sp_MusteriListele --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_MusteriListele
    @Arama NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.MusteriID,
        m.AdSoyad
    FROM dbo.Musteriler AS m
    WHERE @Arama IS NULL
       OR LTRIM(RTRIM(@Arama)) = N''
       OR m.AdSoyad LIKE N'%' + @Arama + N'%'
    ORDER BY m.MusteriID DESC;
END;
GO

/* --- PROCEDURE: sp_MusteriSil --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
-- 4. MÜŞTERİ SİL (DELETE)
CREATE OR ALTER PROCEDURE dbo.sp_MusteriSil
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Musteriler
    WHERE MusteriID = @MusteriID;
END;
GO

/* --- PROCEDURE: sp_OdemeAl --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_OdemeAl
    @KiralamaID INT,
    @Tutar DECIMAL(10,2),
    @OdemeTipi NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    IF @Tutar <= 0
        THROW 50004, 'Odeme tutari sifirdan buyuk olmalidir.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Kiralamalar WHERE KiralamaID = @KiralamaID)
        THROW 50005, 'Belirtilen kiralama kaydi bulunamadi.', 1;

    INSERT INTO dbo.Odemeler (KiralamaID, Tutar, OdemeTipi)
    VALUES (@KiralamaID, @Tutar, @OdemeTipi);
END;
GO

/* --- PROCEDURE: sp_Rapor_EnCokKiralayanMusteriler --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- PROCEDURE: sp_Rapor_EnPahaliAraclar --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- PROCEDURE: sp_RaporGetir --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_RaporGetir
    @RaporKod NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF @RaporKod = N'FILO_PANOSU'
        SELECT * FROM dbo.vw_FiloDurumPanosu ORDER BY AracSayisi DESC;
    ELSE IF @RaporKod = N'OPERASYON_AKISI'
        SELECT TOP 50 * FROM dbo.vw_GunlukOperasyonAkisi ORDER BY KayitNo DESC;
    ELSE IF @RaporKod = N'OPERASYON_RADAR'
        SELECT TOP 50 * FROM dbo.vw_OperasyonRadar ORDER BY RiskSkoru DESC, Plaka ASC;
    ELSE IF @RaporKod = N'ODEME_TIPI'
        SELECT * FROM dbo.vw_OdemeTipiOzeti ORDER BY ToplamTutar DESC;
    ELSE IF @RaporKod = N'NET_KAR'
        SELECT * FROM dbo.vw_NetKarOzeti;
    ELSE IF @RaporKod = N'EN_PAHALI_ARAC'
        EXEC dbo.sp_Rapor_EnPahaliAraclar @TopN = 10;
    ELSE IF @RaporKod = N'EN_COK_MUSTERI'
        EXEC dbo.sp_Rapor_EnCokKiralayanMusteriler @TopN = 10;
    ELSE
        THROW 50080, N'Geçersiz @RaporKod değeri.', 1;
END;
GO

/* --- PROCEDURE: sp_RezervasyonIptalEt --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- PROCEDURE: sp_RezervasyonListele --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_RezervasyonListele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.RezervasyonID,
        r.AracID,
        a.Plaka,
        r.MusteriID,
        m.AdSoyad,
        r.BaslangicTarihi,
        r.BitisTarihi,
        r.TahminiTutar,
        r.Durum
    FROM dbo.Rezervasyonlar AS r
    INNER JOIN dbo.Araclar AS a ON a.AracID = r.AracID
    INNER JOIN dbo.Musteriler AS m ON m.MusteriID = r.MusteriID
    ORDER BY r.RezervasyonID DESC;
END;
GO

/* --- PROCEDURE: sp_RezervasyonOlustur --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- PROCEDURE: sp_RezervasyonuKiralamayaCevir --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* ============================================================================
   6) TETIKLEYICILER (TRIGGER)
   ============================================================================ */

/* --- TRIGGER: trg_Araclar_DurumLog (Araclar) --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER TRIGGER dbo.trg_Araclar_DurumLog
ON dbo.Araclar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.AracDurumLoglari (AracID, EskiDurum, YeniDurum)
    SELECT i.AracID, d.Durum, i.Durum
    FROM inserted i
    INNER JOIN deleted d ON i.AracID = d.AracID
    WHERE ISNULL(d.Durum, '') <> ISNULL(i.Durum, '');
END;
GO

/* --- TRIGGER: trg_Bakim_AfterInsert (BakimKayitlari) --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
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

/* --- TRIGGER: trg_Bakim_AfterUpdate (BakimKayitlari) --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- TRIGGER: trg_Kiralamalar_AfterInsert (Kiralamalar) --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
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

/* --- TRIGGER: trg_Kiralamalar_DurumSenkron (Kiralamalar) --- */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
/* =========================================================
   1. KİRALAMA DURUM SENKRON TRIGGER'I
   ========================================================= */
CREATE OR ALTER TRIGGER dbo.trg_Kiralamalar_DurumSenkron
ON dbo.Kiralamalar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT UPDATE(Durum) RETURN;

    -- Tamamlanan veya iptal edilen kiralamaların araçlarını boşa çıkar
    UPDATE a
    SET a.Durum = N'Müsait'
    FROM dbo.Araclar AS a
    INNER JOIN inserted AS i ON i.AracID = a.AracID
    INNER JOIN deleted AS d ON d.KiralamaID = i.KiralamaID
    WHERE ISNULL(d.Durum, N'Aktif') NOT IN (N'Tamamlandı', N'İptal')
      AND i.Durum IN (N'Tamamlandı', N'İptal')
      AND a.Durum <> N'Bakımda'
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.Kiralamalar AS k
          WHERE k.AracID = a.AracID
            AND k.KiralamaID <> i.KiralamaID
            AND ISNULL(k.Durum, N'Aktif') NOT IN (N'Tamamlandı', N'İptal')
      );

    -- Denetim kaydı
    INSERT INTO dbo.KiralamaLog (KiralamaID, AracID, IslemTipi, Aciklama)
    SELECT
        i.KiralamaID,
        i.AracID,
        N'DurumGuncelleme',
        CONCAT(ISNULL(d.Durum, N'-'), N' -> ', ISNULL(i.Durum, N'-'))
    FROM inserted AS i
    INNER JOIN deleted AS d ON d.KiralamaID = i.KiralamaID
    WHERE ISNULL(d.Durum, N'') <> ISNULL(i.Durum, N'');
END;
GO


/* ############################################################################
   BÖLÜM 2 / 3  -  VERİTABANI TUTARLILIK DÜZELTMELERİ (SQL_Duzeltmeler.sql)
   ############################################################################ */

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


/* ############################################################################
   BÖLÜM 3 / 3  -  ÇAKIŞMA TESTİ (SQLQuery1.sql)
   Beklenen çıktı: BAŞARILI! Engellenen Hata Kodu: 50002
   ############################################################################ */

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
