using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace AracKiralamaUI.Pages;

/// <summary>
/// SQLQuery1.sql betiğinin görsel hali: sp_KiralamaEkle'nin çakışan kiralamayı
/// 50002 hatası ile engellediğini doğrular. Test kaydı her durumda geri alınır.
/// </summary>
public class CakismaTestiPage : PageBase
{
    public override string Key => "test";
    public override string Title => "Çakışma Testi";

    private static readonly Color ConsoleBg = Color.FromArgb(15, 23, 42);
    private static readonly Color ConsoleFg = Color.FromArgb(226, 232, 240);
    private static readonly Color ConsoleMuted = Color.FromArgb(148, 163, 184);
    private static readonly Color ConsoleStep = Color.FromArgb(147, 197, 253);
    private static readonly Color ConsoleOk = Color.FromArgb(74, 222, 128);
    private static readonly Color ConsoleErr = Color.FromArgb(248, 113, 113);
    private static readonly Color ConsoleWarn = Color.FromArgb(251, 191, 36);

    private readonly Card _banner;
    private readonly Label _lblBannerTitle;
    private readonly Label _lblBannerSub;
    private readonly UiButton _btnRun;
    private readonly Label _lblStep1, _lblStep2, _lblStep3;
    private readonly DataGridView _gridRef = Ui.Grid();
    private readonly RichTextBox _txtConsole = new();
    private bool _running;

    public CakismaTestiPage(Action<string> setStatus)
        : base(setStatus, "Çakışma Testi", "SQLQuery1.sql betiğinin görsel hali: sp_KiralamaEkle çakışan kiralamayı engelliyor mu?")
    {
        // ---------------- sonuç bandı
        _banner = new Card { Dock = DockStyle.Top, Height = 94, Padding = new Padding(20, 12, 16, 12) };
        _btnRun = Ui.Button("▶  Testi Çalıştır", Theme.Primary, (_, _) => RunTest(), 46, 196);
        _btnRun.Dock = DockStyle.Right;

        var left = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Card };
        _lblBannerTitle = new Label
        {
            Text = "Test henüz çalıştırılmadı",
            Font = Theme.F(13.5f, FontStyle.Bold),
            ForeColor = Theme.Text,
            Dock = DockStyle.Top,
            Height = 32,
            BackColor = Theme.Card
        };
        _lblBannerSub = new Label
        {
            Text = "Başlamak için 'Testi Çalıştır' butonuna basın. Test veri değiştirmez; yalnızca doğrulama yapar.",
            Font = Theme.F(9.25f),
            ForeColor = Theme.Muted,
            Dock = DockStyle.Fill,
            BackColor = Theme.Card
        };
        left.Controls.Add(_lblBannerSub);
        left.Controls.Add(_lblBannerTitle);
        _banner.Controls.Add(left);
        _banner.Controls.Add(_btnRun);

        // ---------------- adım kartları
        var steps = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 132,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = Theme.Bg
        };
        for (int i = 0; i < 3; i++) steps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));

        var c1 = StepCard("1", "Bütünlük Kontrolü",
            "Aynı araçta birden fazla 'Aktif' kiralama var mı? (Sonuç boş dönmeli)", out _lblStep1);
        var c2 = StepCard("2", "Referans Kaydı",
            "Test için en güncel 'Aktif' kiralama ve tarih aralığı okunur.", out _lblStep2);
        var c3 = StepCard("3", "Çakışma Testi",
            "Aynı araç + aynı tarih aralığı + farklı müşteri ile sp_KiralamaEkle çağrılır. Beklenen: Hata 50002.", out _lblStep3);

        c1.Margin = new Padding(0, 0, 12, 12);
        c2.Margin = new Padding(0, 0, 12, 12);
        c3.Margin = new Padding(0, 0, 0, 12);
        steps.Controls.Add(c1, 0, 0);
        steps.Controls.Add(c2, 1, 0);
        steps.Controls.Add(c3, 2, 0);

        // ---------------- alt bölüm: referans tablo + konsol
        var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Theme.Bg };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));

        var refCard = PageLayout.GridCard("Adım 2 · Referans Kiralama Kaydı", _gridRef);
        refCard.Margin = new Padding(0, 0, 12, 0);

        var consoleCard = new Card { Dock = DockStyle.Fill, Padding = new Padding(14, 10, 14, 14) };
        var consoleTitle = new Label
        {
            Text = "Konsol Çıktısı (SSMS Messages)",
            Dock = DockStyle.Top,
            Height = 34,
            Font = Theme.H3,
            ForeColor = Theme.Text,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _txtConsole.Dock = DockStyle.Fill;
        _txtConsole.ReadOnly = true;
        _txtConsole.BackColor = ConsoleBg;
        _txtConsole.ForeColor = ConsoleFg;
        _txtConsole.Font = new Font("Consolas", 9.25f);
        _txtConsole.BorderStyle = BorderStyle.None;
        _txtConsole.DetectUrls = false;
        _txtConsole.WordWrap = true;
        _txtConsole.Text = "  Test çalıştırılınca adım adım çıktı burada görünecek..." + Environment.NewLine;
        consoleCard.Controls.Add(_txtConsole);
        consoleCard.Controls.Add(consoleTitle);

        split.Controls.Add(refCard, 0, 0);
        split.Controls.Add(consoleCard, 1, 0);

        Body.Controls.Add(split);
        Body.Controls.Add(steps);
        Body.Controls.Add(_banner);
    }

    public override void RefreshData()
    {
        SetStatus("Çakışma Testi hazır · 'Testi Çalıştır' ile doğrulamayı başlatın");
    }

    private static Card StepCard(string no, string title, string desc, out Label status)
    {
        var card = new Card { Padding = new Padding(16, 12, 14, 10), Dock = DockStyle.Fill };
        var lblDesc = new Label
        {
            Text = desc,
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            Dock = DockStyle.Fill
        };
        status = new Label
        {
            Text = "⏳ Bekliyor",
            Font = Theme.SmallBold,
            ForeColor = Theme.Muted,
            Dock = DockStyle.Bottom,
            Height = 24,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var lblTitle = new Label
        {
            Text = $"{no} · {title}",
            Font = Theme.H3,
            ForeColor = Theme.Text,
            Dock = DockStyle.Top,
            Height = 28,
            TextAlign = ContentAlignment.MiddleLeft
        };
        card.Controls.Add(lblDesc);
        card.Controls.Add(status);
        card.Controls.Add(lblTitle);
        return card;
    }

    private void SetStep(Label lbl, string text, Color color)
    {
        lbl.Text = text;
        lbl.ForeColor = color;
    }

    private void SetBanner(string title, string sub, Color color)
    {
        _lblBannerTitle.Text = title;
        _lblBannerTitle.ForeColor = color;
        _lblBannerSub.Text = sub;
    }

    private void Log(string text, Color? color = null)
    {
        _txtConsole.SelectionStart = _txtConsole.TextLength;
        _txtConsole.SelectionLength = 0;
        _txtConsole.SelectionColor = color ?? ConsoleFg;
        _txtConsole.AppendText(text + Environment.NewLine);
        _txtConsole.SelectionColor = _txtConsole.ForeColor;
        _txtConsole.SelectionStart = _txtConsole.TextLength;
        _txtConsole.ScrollToCaret();
    }

    private void RunTest()
    {
        if (_running) return;
        _running = true;
        _btnRun.Enabled = false;
        _txtConsole.Clear();
        _gridRef.DataSource = null;
        SetStep(_lblStep1, "⏳ Çalışıyor...", Theme.Muted);
        SetStep(_lblStep2, "⏳ Bekliyor", Theme.Muted);
        SetStep(_lblStep3, "⏳ Bekliyor", Theme.Muted);
        SetBanner("Test çalışıyor...", "sp_KiralamaEkle çakışma kontrolü doğrulanıyor", Theme.Primary);
        SetStatus("Çakışma testi çalıştırılıyor...");
        Application.DoEvents();

        try
        {
            using var conn = new SqlConnection(Db.ConnStr);
            conn.Open();

            // ---------------- Adım 1
            Log("SQLQuery1.sql  ·  Çakışma Testi", ConsoleStep);
            Log("──────────────────────────────────────────────────────", ConsoleMuted);
            Log("[Adım 1] Aynı araçta birden fazla 'Aktif' kiralama kontrol ediliyor...", ConsoleStep);

            int cakisan = 0;
            using (var cmd = new SqlCommand(
                @"SELECT AracID, COUNT(*) AS AktifKiralamaSayisi
                  FROM dbo.Kiralamalar
                  WHERE Durum = N'Aktif'
                  GROUP BY AracID
                  HAVING COUNT(*) > 1;", conn))
            using (var rd = cmd.ExecuteReader())
            {
                while (rd.Read()) cakisan++;
            }

            if (cakisan == 0)
            {
                Log("  ✓ Sonuç: BOŞ (0 satır) — çakışan aktif kayıt yok.", ConsoleOk);
                SetStep(_lblStep1, "✓ Boş sonuç — çakışan kayıt yok", Theme.Success);
            }
            else
            {
                Log($"  ⚠ Sonuç: {cakisan} araçta çakışan aktif kiralama var!", ConsoleWarn);
                SetStep(_lblStep1, $"⚠ {cakisan} çakışan kayıt bulundu", Theme.Danger);
            }

            // ---------------- Adım 2
            Log("[Adım 2] Test için güncel 'Aktif' kiralama kaydı okunuyor...", ConsoleStep);
            var refDt = new DataTable();
            using (var da = new SqlDataAdapter(
                @"SELECT TOP 1 KiralamaID, AracID, MusteriID, BaslangicTarihi, BitisTarihi, Durum
                  FROM dbo.Kiralamalar
                  WHERE Durum = N'Aktif'
                  ORDER BY KiralamaID DESC;", conn))
            {
                da.Fill(refDt);
            }

            if (refDt.Rows.Count == 0)
            {
                Log("  ⚠ Test edilecek 'Aktif' kiralama kaydı bulunamadı. Test atlanıyor.", ConsoleWarn);
                SetStep(_lblStep2, "⚠ Aktif kiralama yok", Theme.Warning);
                SetStep(_lblStep3, "— Atlandı", Theme.Muted);
                SetBanner("Test edilecek uygun kayıt bulunamadı",
                    "Kiralamalar tablosunda Durum = 'Aktif' olan en az bir kayıt bulunmalıdır.", Theme.Warning);
                SetStatus("Çakışma testi atlandı · aktif kiralama kaydı bulunamadı");
                return;
            }

            _gridRef.DataSource = refDt;
            Ui.Weights(_gridRef, ("KiralamaID", 100), ("AracID", 0), ("MusteriID", 0), ("BaslangicTarihi", 104), ("BitisTarihi", 92), ("Durum", 90));
            var row = refDt.Rows[0];
            int kiralamaId = Convert.ToInt32(row["KiralamaID"]);
            int aracId = Convert.ToInt32(row["AracID"]);
            DateTime bas = Convert.ToDateTime(row["BaslangicTarihi"]);
            DateTime bit = Convert.ToDateTime(row["BitisTarihi"]);
            Log($"  • Referans kiralama: #{kiralamaId} | Araç #{aracId} | {bas:dd.MM.yyyy} → {bit:dd.MM.yyyy}", ConsoleFg);
            SetStep(_lblStep2, $"✓ Referans: Kiralama #{kiralamaId} / Araç #{aracId}", Theme.Success);

            int? GetInt(string sql)
            {
                using var c = new SqlCommand(sql, conn);
                var o = c.ExecuteScalar();
                return o == null || o == DBNull.Value ? null : Convert.ToInt32(o);
            }

            int? musteriId = GetInt("SELECT TOP 1 MusteriID FROM dbo.Musteriler ORDER BY MusteriID DESC;");
            int? personelId = GetInt("SELECT TOP 1 PersonelID FROM dbo.Kiralamalar WHERE Durum = N'Aktif';");
            int? subeId = GetInt("SELECT TOP 1 AlisSubeID FROM dbo.Kiralamalar WHERE Durum = N'Aktif';");

            if (musteriId == null || personelId == null || subeId == null)
            {
                Log("  ⚠ Test için gerekli müşteri / personel / şube kaydı bulunamadı.", ConsoleWarn);
                SetStep(_lblStep3, "— Atlandı", Theme.Muted);
                SetBanner("Test için yeterli veri yok",
                    "Müşteriler, Kiralamalar ve Şubeler tablolarında gerekli kayıtlar bulunmalıdır.", Theme.Warning);
                SetStatus("Çakışma testi atlandı · gerekli kayıtlar eksik");
                return;
            }

            // ---------------- Adım 3
            Log("[Adım 3] sp_KiralamaEkle çakışan tarih aralığıyla çağrılıyor...", ConsoleStep);
            Log($"  • @AracID={aracId}, @MusteriID={musteriId}, @PersonelID={personelId}, @AlisSubeID=@TeslimSubeID={subeId}", ConsoleMuted);
            Log($"  • @BaslangicTarihi='{bas:yyyy-MM-dd}', @BitisTarihi='{bit:yyyy-MM-dd}', @ToplamTutar=1500.00, @OdemeTipi='Kart'", ConsoleMuted);

            bool engellendi = false;
            int hataNo = 0;
            string hataMesaj = "";

            // Dış işlem (transaction): yordam çakışmayı engellemezse bile test kaydı geri alınır.
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    using var cmd = new SqlCommand("dbo.sp_KiralamaEkle", conn, tx)
                    {
                        CommandType = CommandType.StoredProcedure,
                        CommandTimeout = 30
                    };
                    cmd.Parameters.AddWithValue("@AracID", aracId);
                    cmd.Parameters.AddWithValue("@MusteriID", musteriId.Value);
                    cmd.Parameters.AddWithValue("@PersonelID", personelId.Value);
                    cmd.Parameters.AddWithValue("@AlisSubeID", subeId.Value);
                    cmd.Parameters.AddWithValue("@TeslimSubeID", subeId.Value);
                    cmd.Parameters.AddWithValue("@BaslangicTarihi", bas);
                    cmd.Parameters.AddWithValue("@BitisTarihi", bit);
                    cmd.Parameters.AddWithValue("@ToplamTutar", 1500.00m);
                    cmd.Parameters.AddWithValue("@OdemeTipi", "Kart");
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    hataNo = ex.Number;
                    hataMesaj = ex.Message;
                    engellendi = ex.Number == 50002;
                }
                finally
                {
                    try { tx.Rollback(); } catch { /* işlem zaten kapanmış olabilir */ }
                }
            }

            if (engellendi)
            {
                Log($"  ✓ BAŞARILI! Engellenen Hata Kodu: {hataNo} | Mesaj: {hataMesaj}", ConsoleOk);
                SetStep(_lblStep3, $"✓ Hata {hataNo} ile engellendi", Theme.Success);
                SetBanner("✅ BAŞARILI! Çakışan kiralama engellendi",
                    $"sp_KiralamaEkle beklenen hatayı fırlattı: \"{hataMesaj}\" (Hata {hataNo})", Theme.Success);
                SetStatus($"Çakışma testi BAŞARILI · Hata {hataNo} · Araç #{aracId} · Kayıt eklenmedi");
            }
            else if (hataNo == 0)
            {
                Log("  ✖ BAŞARISIZ: Çakışan kiralama engellenmedi!", ConsoleErr);
                SetStep(_lblStep3, "✖ Çakışan kiralama engellenmedi", Theme.Danger);
                SetBanner("❌ BAŞARISIZ! Çakışan kiralama engellenmedi",
                    "sp_KiralamaEkle çakışmayı reddetmedi; oluşan test kaydı geri alındı.", Theme.Danger);
                SetStatus("Çakışma testi BAŞARISIZ · çakışan kiralama engellenmedi");
            }
            else
            {
                Log($"  ⚠ Beklenmeyen hata: {hataNo} | {hataMesaj}", ConsoleWarn);
                SetStep(_lblStep3, $"⚠ Beklenmeyen hata: {hataNo}", Theme.Warning);
                SetBanner($"⚠ Beklenmeyen hata ({hataNo})", hataMesaj, Theme.Warning);
                SetStatus($"Çakışma testi · beklenmeyen hata {hataNo}");
            }
        }
        catch (SqlException ex)
        {
            Log("SQL Hatası: " + ex.Message, ConsoleErr);
            SetBanner("SQL Hatası", ex.Message, Theme.Danger);
            SetStatus($"SQL Hatası ({ex.Number}): {ex.Message}");
        }
        catch (Exception ex)
        {
            Log("Hata: " + ex.Message, ConsoleErr);
            SetBanner("Hata", ex.Message, Theme.Danger);
            SetStatus("Hata: " + ex.Message);
        }
        finally
        {
            _running = false;
            _btnRun.Enabled = true;
        }
    }
}
