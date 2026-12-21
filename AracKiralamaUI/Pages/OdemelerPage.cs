using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace AracKiralamaUI.Pages;

public class OdemelerPage : PageBase
{
    public override string Key => "odemeler";
    public override string Title => "Ödemeler";

    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly DataGridView _grid = Ui.Grid();
    private readonly FlowLayoutPanel _pnlTop = new() { Dock = DockStyle.Top, Height = 46, BackColor = Theme.Bg, WrapContents = false };
    private readonly List<UiButton> _pills = new();
    private UiButton _defaultPill;
    private UiButton _activePill;
    private Func<DataTable> _loader;
    private string _viewName = "Ödemeler";

    private readonly ComboBox _cboKiralama = Ui.Combo();
    private readonly NumericUpDown _numTutar = Ui.Money();
    private readonly ComboBox _cboTip = Ui.Combo();
    private DataTable _kiralamaLookup;
    private bool _formLoading;

    public OdemelerPage(Action<string> setStatus)
        : base(setStatus, "Ödemeler", "Ödeme kayıtları, ciro özetleri ve yeni ödeme alma işlemi (sp_OdemeAl)")
    {
        // ---------------- sağ form
        var right = PageLayout.RightForm("Yeni Ödeme", "dbo.sp_OdemeAl", out var flow);

        _cboTip.Items.AddRange(new object[] { "Nakit", "KrediKarti", "Havale" });
        _cboTip.SelectedIndex = 0;

        Ui.AddField(flow, "Kiralama", _cboKiralama);
        Ui.AddField(flow, "Tutar (₺)", _numTutar);
        Ui.AddField(flow, "Ödeme Tipi", _cboTip);

        var btnOdeme = Ui.Button("💳  Ödeme Al", Theme.Success, (_, _) => OdemeAl(), 40, 312);
        btnOdeme.Margin = new Padding(0, 10, 0, 8);
        flow.Controls.Add(btnOdeme);

        flow.Controls.Add(new Label
        {
            Text = "İpucu: Kiralama seçilince tutar otomatik dolar; dilerseniz değiştirebilirsiniz.",
            AutoSize = false,
            Width = 304,
            Height = 54,
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            BackColor = Theme.Card,
            Margin = new Padding(0, 4, 0, 0)
        });

        _cboKiralama.SelectedIndexChanged += (_, _) => UpdateTutarFromKiralama();

        // ---------------- üst görünüm sekmeleri
        Pill("Ödemeler", "Ödemeler",
            () => Db.Query(@"
                SELECT o.OdemeID, o.KiralamaID, a.Plaka, ISNULL(m.AdSoyad, '—') AS Musteri,
                       o.Tutar, o.OdemeTipi, o.OdemeTarihi
                FROM dbo.Odemeler AS o
                INNER JOIN dbo.Kiralamalar AS k ON k.KiralamaID = o.KiralamaID
                INNER JOIN dbo.Araclar AS a ON a.AracID = k.AracID
                LEFT JOIN dbo.Musteriler AS m ON m.MusteriID = k.MusteriID
                ORDER BY o.OdemeID DESC;"));
        Pill("Ciro Özeti (vw_CiroOzeti)", "vw_CiroOzeti",
            () => Db.Query("SELECT * FROM dbo.vw_CiroOzeti;"));
        Pill("Ödeme Tipi Özeti (vw_OdemeTipiOzeti)", "vw_OdemeTipiOzeti",
            () => Db.Query("SELECT * FROM dbo.vw_OdemeTipiOzeti ORDER BY ToplamTutar DESC;"));

        Body.Controls.Add(_grid);
        Body.Controls.Add(_pnlTop);
        Body.Controls.Add(right);
    }

    private void Pill(string text, string viewName, Func<DataTable> loader)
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
        _pnlTop.Controls.Add(btn);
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

    private void LoadView()
    {
        Run(() =>
        {
            var dt = LoadGridInner();
            return $"{_viewName} · {dt.Rows.Count} kayıt";
        });
    }

    private DataTable LoadGridInner()
    {
        var dt = _loader();
        _grid.DataSource = dt;
        Ui.Weights(_grid, ("OdemeID", 42), ("KiralamaID", 96), ("Plaka", 100), ("Musteri", 130), ("Tutar", 88), ("OdemeTipi", 112), ("OdemeTarihi", 140));
        return dt;
    }

    private void ReloadLookups()
    {
        _formLoading = true;
        try
        {
            _kiralamaLookup = Db.Query(@"
                SELECT
                    k.KiralamaID,
                    k.ToplamTutar,
                    '#' + CAST(k.KiralamaID AS VARCHAR(10)) + '  ·  ' + a.Plaka +
                    '  ·  ' + ISNULL(m.AdSoyad, 'Kurumsal') AS Goster
                FROM dbo.Kiralamalar AS k
                INNER JOIN dbo.Araclar AS a ON a.AracID = k.AracID
                LEFT JOIN dbo.Musteriler AS m ON m.MusteriID = k.MusteriID
                ORDER BY k.KiralamaID DESC;");
            PageLayout.BindCombo(_cboKiralama, _kiralamaLookup, "KiralamaID", "Goster");
        }
        finally
        {
            _formLoading = false;
        }
        UpdateTutarFromKiralama();
    }

    private void UpdateTutarFromKiralama()
    {
        if (_formLoading || _kiralamaLookup == null || _cboKiralama.SelectedValue == null) return;
        try
        {
            int id = Convert.ToInt32(_cboKiralama.SelectedValue);
            foreach (DataRow r in _kiralamaLookup.Rows)
            {
                if (Convert.ToInt32(r["KiralamaID"]) == id)
                {
                    _numTutar.Value = Math.Min(_numTutar.Maximum, Convert.ToDecimal(r["ToplamTutar"]));
                    break;
                }
            }
        }
        catch { /* önemsiz */ }
    }

    public override void RefreshData()
    {
        Run(() =>
        {
            if (_activePill == null) SetActive(_defaultPill);
            ReloadLookups();
            var dt = LoadGridInner();
            return $"{_viewName} · {dt.Rows.Count} kayıt";
        });
    }

    private void OdemeAl()
    {
        if (_cboKiralama.SelectedValue == null)
        {
            Ui.Warn(this, "Ödeme alınacak kiralamayı seçin.");
            return;
        }
        if (_numTutar.Value <= 0)
        {
            Ui.Warn(this, "Tutar sıfırdan büyük olmalıdır.");
            return;
        }
        int kiralamaId = Convert.ToInt32(_cboKiralama.SelectedValue);
        decimal tutar = _numTutar.Value;
        string tip = _cboTip.SelectedItem?.ToString() ?? "Nakit";

        Run(() =>
        {
            Db.Exec("sp_OdemeAl", ("@KiralamaID", kiralamaId), ("@Tutar", tutar), ("@OdemeTipi", tip));
            Ui.Info(this, $"Ödeme alındı.\n\nKiralama: #{kiralamaId}\nTutar: {tutar.ToString("N2", Tr)} ₺\nÖdeme tipi: {tip}", "Ödeme Alındı");
            ReloadLookups();
            if (_loader == null) SetActive(_defaultPill);
            var dt = LoadGridInner();
            return $"Ödeme alındı · Kiralama #{kiralamaId} · {tutar.ToString("N2", Tr)} ₺ · {dt.Rows.Count} kayıt";
        });
    }
}
