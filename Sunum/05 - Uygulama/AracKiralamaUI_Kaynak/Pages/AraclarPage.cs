using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AracKiralamaUI.Pages;

public class AraclarPage : PageBase
{
    public override string Key => "araclar";
    public override string Title => "Araçlar";

    private const string TemelSorgu = @"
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
        LEFT JOIN dbo.AracModelleri AS md ON md.ModelID = a.ModelID
        LEFT JOIN dbo.AracMarkalari AS mk ON mk.MarkaID = md.MarkaID";

    private readonly DataGridView _grid = Ui.Grid();
    private readonly TextBox _txtArama = Ui.TextBox(190, "Plaka veya durum ara...");
    private readonly CheckBox _chkMusait = new()
    {
        Text = "Sadece müsait",
        AutoSize = true,
        Font = Theme.Body,
        ForeColor = Theme.Text,
        Margin = new Padding(0, 8, 12, 0)
    };
    private readonly Label _lblView = new()
    {
        AutoSize = true,
        Font = Theme.SmallBold,
        ForeColor = Theme.Muted,
        Margin = new Padding(4, 11, 0, 0)
    };
    private readonly List<UiButton> _pills = new();
    private UiButton _defaultPill;
    private UiButton _activePill;
    private Func<DataTable> _loader;
    private string _viewName = "Tüm Araçlar";

    public AraclarPage(Action<string> setStatus)
        : base(setStatus, "Araçlar", "Filo listesi, segment filtreleri, özet görünümler ve bakım durumu yönetimi")
    {
        _txtArama.Margin = new Padding(0, 5, 8, 0);

        var row1 = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = Theme.Bg,
            WrapContents = false
        };
        var btnAra = Ui.GhostButton("🔍  Ara (sp_AracListele)", (_, _) => AramaYap(), 34);
        btnAra.Margin = new Padding(0, 4, 10, 0);
        _chkMusait.Margin = new Padding(0, 9, 14, 0);

        var btnBakimaAl = Ui.Button("🔧  Bakıma Al", Theme.Warning, (_, _) => BakimDurumu(true), 34);
        btnBakimaAl.Margin = new Padding(0, 4, 8, 0);
        var btnBakimdanCikar = Ui.Button("✔  Bakımdan Çıkar", Theme.Success, (_, _) => BakimDurumu(false), 34);
        btnBakimdanCikar.Margin = new Padding(0, 4, 8, 0);

        row1.Controls.Add(_txtArama);
        row1.Controls.Add(btnAra);
        row1.Controls.Add(_chkMusait);
        row1.Controls.Add(btnBakimaAl);
        row1.Controls.Add(btnBakimdanCikar);
        row1.Controls.Add(_lblView);

        var row2 = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = Theme.Bg,
            WrapContents = false
        };

        Pill(row2, "Tüm Araçlar", "Tüm Araçlar",
            () => Db.Query(TemelSorgu + " ORDER BY a.GunlukUcret DESC, a.AracID;"));
        Pill(row2, "Ekonomik", "Ekonomik Segment (< 3.000 ₺)",
            () => Db.Query(TemelSorgu + " WHERE a.GunlukUcret < 3000 ORDER BY a.GunlukUcret ASC;"));
        Pill(row2, "Orta Segment", "Orta Segment (3.000 – 5.000 ₺)",
            () => Db.Query(TemelSorgu + " WHERE a.GunlukUcret >= 3000 AND a.GunlukUcret < 5000 ORDER BY a.GunlukUcret ASC;"));
        Pill(row2, "Lüks Segment", "Lüks Segment (5.000 ₺ +)",
            () => Db.Query(TemelSorgu + " WHERE a.GunlukUcret >= 5000 ORDER BY a.GunlukUcret DESC;"));
        Pill(row2, "Fiyat Özeti", "vw_AracFiyatOzeti",
            () => Db.Query("SELECT * FROM dbo.vw_AracFiyatOzeti;"));
        Pill(row2, "Şube Özeti", "vw_SubeAracOzeti",
            () => Db.Query("SELECT * FROM dbo.vw_SubeAracOzeti;"));
        Pill(row2, "Performans", "vw_AracPerformansOzeti",
            () => Db.Query("SELECT * FROM dbo.vw_AracPerformansOzeti ORDER BY GunlukUcret DESC, AracID;"));
        Pill(row2, "Durum Logları", "AracDurumLoglari (son 30)",
            () => Db.Query("SELECT TOP 30 * FROM dbo.AracDurumLoglari ORDER BY LogID DESC;"));

        Body.Controls.Add(_grid);
        Body.Controls.Add(row2);
        Body.Controls.Add(row1);
    }

    private void Pill(FlowLayoutPanel panel, string text, string viewName, Func<DataTable> loader)
    {
        UiButton btn = null;
        btn = Ui.GhostButton(text, (_, _) =>
        {
            SetActive(btn);
            _loader = loader;
            _viewName = viewName;
            LoadView();
        }, 32);
        btn.Margin = new Padding(0, 6, 6, 0);
        _pills.Add(btn);
        panel.Controls.Add(btn);
        if (_defaultPill == null)
        {
            _defaultPill = btn;
            _loader = loader;
            _viewName = viewName;
        }
    }

    private void SetActive(UiButton active)
    {
        _activePill = active;
        foreach (var p in _pills)
        {
            bool on = p == active;
            p.SetColors(on ? Theme.Primary : Color.FromArgb(226, 232, 240), on ? Color.White : Color.FromArgb(51, 65, 85));
        }
    }

    public override void RefreshData()
    {
        if (_activePill == null) SetActive(_defaultPill);
        LoadView();
    }

    private DataTable LoadGridInner()
    {
        var dt = _loader();
        _grid.DataSource = dt;
        Ui.Weights(_grid, ("AracID", 74), ("Plaka", 100), ("MarkaAdi", 108), ("ModelAdi", 126), ("VitesTipi", 80), ("YakitTipi", 74), ("ModelYili", 64), ("GunlukUcret", 92), ("Durum", 76), ("KiralanmaSayisi", 90), ("BakimSayisi", 64), ("ToplamBakimMaliyeti", 118));
        if (_viewName.StartsWith("AracDurumLoglari"))
            Ui.Weights(_grid, ("LogID", 52), ("KiralamaID", 100), ("AracID", 74), ("IslemTipi", 130), ("Aciklama", 250), ("LogTarihi", 150));
        _lblView.Text = $"Görünüm: {_viewName}";
        return dt;
    }

    private void LoadView()
    {
        Run(() =>
        {
            var dt = LoadGridInner();
            return $"{_viewName} · {dt.Rows.Count} kayıt";
        });
    }

    private void AramaYap()
    {
        SetActive(null);
        object arama = string.IsNullOrWhiteSpace(_txtArama.Text) ? DBNull.Value : _txtArama.Text.Trim();
        bool sadeceMusait = _chkMusait.Checked;
        _loader = () => Db.Sp("sp_AracListele", ("@Arama", arama), ("@SadeceMusait", sadeceMusait));
        _viewName = "sp_AracListele" + (sadeceMusait ? " · sadece müsait" : "");
        LoadView();
    }

    private void BakimDurumu(bool bakimaAl)
    {
        var id = Ui.SelectedId(_grid, "AracID");
        if (id == null)
        {
            Ui.Warn(this, "Önce listeden bir araç seçin.");
            return;
        }
        if (!Ui.Confirm(this, $"Araç #{id} {(bakimaAl ? "bakıma alınsın mı?" : "bakımdan çıkarılsın mı?")}\n\ndbo.sp_AracBakimDurumuDegistir çağrılacak."))
            return;

        Run(() =>
        {
            var dt = Db.Sp("sp_AracBakimDurumuDegistir", ("@AracID", id.Value), ("@BakimaAl", bakimaAl));
            if (dt.Rows.Count > 0)
            {
                var r = dt.Rows[0];
                Ui.Info(this, $"Araç: {r["Plaka"]}\nYeni durum: {r["YeniDurum"]}\nRozet: {r["Rozet"]}",
                    bakimaAl ? "Bakıma Alındı" : "Bakımdan Çıkarıldı");
            }
            LoadGridInner();
            return $"Araç #{id} durumu güncellendi · {_viewName}";
        });
    }
}
