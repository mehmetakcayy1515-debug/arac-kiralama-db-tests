using System.Globalization;
using Microsoft.Data.SqlClient;

namespace AracKiralamaTasarim;

/// <summary>Araçlar görünümündeki tek bir filo satırı.</summary>
internal sealed class AracSatiri
{
    public int AracID { get; set; }
    public string Plaka { get; set; } = "";
    public string Marka { get; set; } = "";
    public string Model { get; set; } = "";
    public string Vites { get; set; } = "";
    public string Yakit { get; set; } = "";
    public int Yil { get; set; }
    public decimal GunlukUcret { get; set; }
    public string Durum { get; set; } = "";
}

/// <summary>
/// Görsel tasarımın veri kaynağı. Öncelikle canlı AracKiralama14DB veritabanından okur;
/// veritabanına ulaşılamazsa gömülü anlık görüntüyü (22.12.2026 tarihli son durum) kullanır.
/// </summary>
internal sealed class PosterData
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public List<AracSatiri> Araclar { get; } = new();
    public int AracSayisi { get; set; }
    public int MusaitSayisi { get; set; }
    public int KiradaSayisi { get; set; }
    public int BakimdaSayisi { get; set; }
    public int KiralamaToplam { get; set; }
    public int TamamlananSayisi { get; set; }
    public int AktifSayisi { get; set; }
    public int IptalSayisi { get; set; }
    public decimal ToplamCiro { get; set; }
    public int RezervasyonSayisi { get; set; }
    public bool CanliVeri { get; set; }

    // SQL_Duzeltmeler.sql'in kapsadığı nesneler (betiğin sabit özeti)
    public const int DuzeltilenSakliYordam = 12;
    public const int DuzeltilenTetikleyici = 3;
    public const int DuzeltilenGorunum = 2;
    public const int EklenenCheckKisiti = 3;

    public string AracOzet => $"{AracSayisi} araç · {KiralamaToplam} kiralama · {RezervasyonSayisi} rezervasyon";
    public string CiroText => ToplamCiro.ToString("N2", Tr) + " ₺";

    public static PosterData Load()
    {
        try { return LoadFromDatabase(); }
        catch { return Snapshot(); }
    }

    private static PosterData LoadFromDatabase()
    {
        string cs = Environment.GetEnvironmentVariable("ARAC_CONNSTR")
            ?? "Server=localhost;Database=AracKiralama14DB;Trusted_Connection=True;TrustServerCertificate=True;";
        var baseCsb = new SqlConnectionStringBuilder(cs);
        baseCsb.ConnectTimeout = Math.Min(baseCsb.ConnectTimeout, 3);
        if (string.IsNullOrEmpty(baseCsb.ApplicationName)) baseCsb.ApplicationName = "AracKiralamaTasarim";

        using var conn = new SqlConnection(baseCsb.ConnectionString);
        conn.Open();

        var d = new PosterData { CanliVeri = true };

        using (var cmd = new SqlCommand(@"
SELECT a.AracID, a.Plaka, mk.MarkaAdi, md.ModelAdi, md.VitesTipi, md.YakitTipi,
       a.ModelYili, a.GunlukUcret, a.Durum
FROM dbo.Araclar AS a
INNER JOIN dbo.AracModelleri AS md ON md.ModelID = a.ModelID
INNER JOIN dbo.AracMarkalari AS mk ON mk.MarkaID = md.MarkaID
ORDER BY a.GunlukUcret DESC, a.AracID;", conn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                d.Araclar.Add(new AracSatiri
                {
                    AracID = r.GetInt32(0),
                    Plaka = r.GetString(1),
                    Marka = r.GetString(2),
                    Model = r.GetString(3),
                    Vites = r.GetString(4),
                    Yakit = r.GetString(5),
                    Yil = r.GetInt32(6),
                    GunlukUcret = r.GetDecimal(7),
                    Durum = r.GetString(8)
                });
            }
        }
        if (d.Araclar.Count == 0) throw new InvalidOperationException("Araç kaydı bulunamadı.");

        d.AracSayisi = d.Araclar.Count;
        d.MusaitSayisi = d.Araclar.Count(x => x.Durum == "Müsait");
        d.KiradaSayisi = d.Araclar.Count(x => x.Durum == "Kirada");
        d.BakimdaSayisi = d.Araclar.Count(x => x.Durum == "Bakımda");

        using (var cmd = new SqlCommand("SELECT Durum, COUNT(*) FROM dbo.Kiralamalar GROUP BY Durum;", conn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                string durum = r.GetString(0);
                int n = r.GetInt32(1);
                d.KiralamaToplam += n;
                switch (durum)
                {
                    case "Aktif": d.AktifSayisi = n; break;
                    case "Tamamlandı": d.TamamlananSayisi = n; break;
                    case "İptal": d.IptalSayisi = n; break;
                }
            }
        }

        using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Rezervasyonlar;", conn))
            d.RezervasyonSayisi = Convert.ToInt32(cmd.ExecuteScalar());

        // Toplam ciro KPI görünümünden gelir (Tamamlanan + Aktif kiralamalar)
        using (var cmd = new SqlCommand("EXEC dbo.sp_KpiOzetGetir;", conn))
        using (var r = cmd.ExecuteReader())
        {
            if (r.Read())
            {
                int idx = r.GetOrdinal("ToplamCiro");
                d.ToplamCiro = r.IsDBNull(idx) ? 0m : Convert.ToDecimal(r.GetValue(idx));
            }
        }

        return d;
    }

    /// <summary>Veritabanına ulaşılamadığında kullanılan gömülü anlık görüntü (canlı DB ile birebir aynı).</summary>
    public static PosterData Snapshot()
    {
        var d = new PosterData
        {
            CanliVeri = false,
            AracSayisi = 15,
            MusaitSayisi = 13,
            KiradaSayisi = 2,
            BakimdaSayisi = 0,
            KiralamaToplam = 81,
            TamamlananSayisi = 77,
            AktifSayisi = 2,
            IptalSayisi = 2,
            ToplamCiro = 96380m,
            RezervasyonSayisi = 1
        };

        d.Araclar.AddRange(new[]
        {
            new AracSatiri { AracID = 13, Plaka = "07PRS911", Marka = "Porsche", Model = "Porsche Macan", Vites = "Otomatik", Yakit = "Benzin", Yil = 2024, GunlukUcret = 9500m, Durum = "Müsait" },
            new AracSatiri { AracID = 12, Plaka = "35VLV900", Marka = "Volvo", Model = "Volvo XC90", Vites = "Otomatik", Yakit = "Hibrit", Yil = 2024, GunlukUcret = 7200m, Durum = "Müsait" },
            new AracSatiri { AracID = 9, Plaka = "34VIP901", Marka = "Mercedes-Benz", Model = "Mercedes-Benz E200", Vites = "Otomatik", Yakit = "Hibrit", Yil = 2024, GunlukUcret = 6500m, Durum = "Müsait" },
            new AracSatiri { AracID = 10, Plaka = "34BMW520", Marka = "BMW", Model = "BMW 520i", Vites = "Otomatik", Yakit = "Benzin", Yil = 2024, GunlukUcret = 6200m, Durum = "Müsait" },
            new AracSatiri { AracID = 11, Plaka = "06AUD604", Marka = "Audi", Model = "Audi A6", Vites = "Otomatik", Yakit = "Dizel", Yil = 2023, GunlukUcret = 5800m, Durum = "Kirada" },
            new AracSatiri { AracID = 15, Plaka = "06PGT508", Marka = "Peugeot", Model = "Peugeot 3008", Vites = "Otomatik", Yakit = "Hibrit", Yil = 2023, GunlukUcret = 4250m, Durum = "Müsait" },
            new AracSatiri { AracID = 16, Plaka = "35NQN615", Marka = "Nissan", Model = "Nissan Qashqai", Vites = "Otomatik", Yakit = "Hibrit", Yil = 2023, GunlukUcret = 3950m, Durum = "Müsait" },
            new AracSatiri { AracID = 18, Plaka = "07MZD926", Marka = "Mazda", Model = "Mazda CX-30", Vites = "Otomatik", Yakit = "Benzin", Yil = 2022, GunlukUcret = 3750m, Durum = "Müsait" },
            new AracSatiri { AracID = 14, Plaka = "34SKD742", Marka = "Skoda", Model = "Skoda Octavia", Vites = "Otomatik", Yakit = "Dizel", Yil = 2023, GunlukUcret = 3450m, Durum = "Müsait" },
            new AracSatiri { AracID = 17, Plaka = "16HND384", Marka = "Honda", Model = "Honda Civic", Vites = "Otomatik", Yakit = "Benzin", Yil = 2022, GunlukUcret = 3300m, Durum = "Müsait" },
            new AracSatiri { AracID = 7, Plaka = "35EGE281", Marka = "Hyundai", Model = "Hyundai i20", Vites = "Manuel", Yakit = "Benzin", Yil = 2024, GunlukUcret = 2100m, Durum = "Müsait" },
            new AracSatiri { AracID = 6, Plaka = "06BDR534", Marka = "Volkswagen", Model = "Volkswagen Golf", Vites = "Otomatik", Yakit = "Dizel", Yil = 2022, GunlukUcret = 1850m, Durum = "Müsait" },
            new AracSatiri { AracID = 5, Plaka = "34MTR792", Marka = "Renault", Model = "Renault Clio", Vites = "Manuel", Yakit = "Benzin", Yil = 2024, GunlukUcret = 1600m, Durum = "Müsait" },
            new AracSatiri { AracID = 1, Plaka = "15 AB 123", Marka = "Toyota", Model = "Corolla", Vites = "Otomatik", Yakit = "Benzin", Yil = 2024, GunlukUcret = 1500m, Durum = "Kirada" },
            new AracSatiri { AracID = 4, Plaka = "34KRL418", Marka = "Toyota", Model = "Toyota Corolla", Vites = "Otomatik", Yakit = "Hibrit", Yil = 2023, GunlukUcret = 1350m, Durum = "Müsait" }
        });
        return d;
    }
}
