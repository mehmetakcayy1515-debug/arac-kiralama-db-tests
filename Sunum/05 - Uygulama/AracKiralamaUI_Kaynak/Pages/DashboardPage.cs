using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace AracKiralamaUI.Pages;

public class DashboardPage : PageBase
{
    public override string Key => "dashboard";
    public override string Title => "Genel Bakış";

    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly KpiCard _kpiArac, _kpiMusait, _kpiAktif, _kpiRez, _kpiCiro;
    private readonly DataGridView _gFilo, _gRadar, _gSube, _gOdeme;

    public DashboardPage(Action<string> setStatus)
        : base(setStatus, "Genel Bakış", "Filonun anlık durumu, KPI özetleri ve operasyon radarı")
    {
        // ---- KPI kartları
        var kpiRow = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 116,
            ColumnCount = 5,
            RowCount = 1,
            BackColor = Theme.Bg,
            Margin = Padding.Empty
        };
        for (int i = 0; i < 5; i++) kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));

        _kpiArac = new KpiCard("TOPLAM ARAÇ", Theme.Primary, "filodaki araç");
        _kpiMusait = new KpiCard("MÜSAİT ARAÇ", Theme.Success, "kiralamaya hazır");
        _kpiAktif = new KpiCard("AKTİF KİRALAMA", Theme.Sky, "devam eden kayıt");
        _kpiRez = new KpiCard("BEKLEYEN REZERVASYON", Theme.Warning, "onay bekleyen");
        _kpiCiro = new KpiCard("TOPLAM CİRO", Theme.Violet, "tüm kiralamalar");

        var cards = new[] { _kpiArac, _kpiMusait, _kpiAktif, _kpiRez, _kpiCiro };
        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].Dock = DockStyle.Fill;
            cards[i].Margin = new Padding(0, 0, i == cards.Length - 1 ? 0 : 12, 12);
            kpiRow.Controls.Add(cards[i], i, 0);
        }

        // ---- alt tablo alanı
        var gridArea = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Theme.Bg
        };
        gridArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
        gridArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
        gridArea.RowStyles.Add(new RowStyle(SizeType.Percent, 46f));
        gridArea.RowStyles.Add(new RowStyle(SizeType.Percent, 54f));

        _gFilo = Ui.Grid();
        _gRadar = Ui.Grid();
        _gSube = Ui.Grid();
        _gOdeme = Ui.Grid();

        AddCell(gridArea, PageLayout.GridCard("Filo Durum Panosu", _gFilo), 0, 0, new Padding(0, 0, 12, 12));
        AddCell(gridArea, PageLayout.GridCard("Operasyon Radarı", _gRadar), 1, 0, new Padding(0, 0, 0, 12));
        AddCell(gridArea, PageLayout.GridCard("Şube Performansı", _gSube), 0, 1, new Padding(0, 0, 12, 0));
        AddCell(gridArea, PageLayout.GridCard("Ödeme Tipi Özeti", _gOdeme), 1, 1, Padding.Empty);

        Body.Controls.Add(gridArea);
        Body.Controls.Add(kpiRow);
    }

    private static void AddCell(TableLayoutPanel panel, Control control, int col, int row, Padding margin)
    {
        control.Dock = DockStyle.Fill;
        control.Margin = margin;
        panel.Controls.Add(control, col, row);
    }

    public override void RefreshData()
    {
        Run(() =>
        {
            var kpi = Db.Sp("sp_KpiOzetGetir");
            if (kpi.Rows.Count > 0)
            {
                var r = kpi.Rows[0];
                _kpiArac.SetValue(Convert.ToInt32(r["ToplamArac"]).ToString(Tr));
                _kpiMusait.SetValue(Convert.ToInt32(r["MusaitArac"]).ToString(Tr));
                _kpiAktif.SetValue(Convert.ToInt32(r["AktifKiralama"]).ToString(Tr));
                _kpiRez.SetValue(Convert.ToInt32(r["BekleyenRezervasyon"]).ToString(Tr));
                _kpiCiro.SetValue(Convert.ToDecimal(r["ToplamCiro"]).ToString("N2", Tr) + " ₺");
            }

            _gFilo.DataSource = Db.Query("SELECT DurumGrubu, AracSayisi, OranYuzde FROM dbo.vw_FiloDurumPanosu ORDER BY AracSayisi DESC;");
            Ui.Weights(_gFilo, ("DurumGrubu", 150), ("AracSayisi", 140), ("OranYuzde", 100));
            _gRadar.DataSource = Db.Query(
                "SELECT TOP 8 Oncelik, RiskSkoru, Plaka, OzetSatir " +
                "FROM dbo.vw_OperasyonRadar ORDER BY RiskSkoru DESC, Plaka ASC;");
            Ui.Weights(_gRadar, ("Oncelik", 128), ("RiskSkoru", 62), ("Plaka", 102), ("OzetSatir", 290));
            _gSube.DataSource = Db.Query("SELECT SubeAdi, ToplamKiralama, AktifKiralama, TamamlananCiro FROM dbo.vw_SubePerformans;");
            Ui.Weights(_gSube, ("SubeAdi", 112), ("ToplamKiralama", 86), ("AktifKiralama", 66), ("TamamlananCiro", 156));
            _gOdeme.DataSource = Db.Query("SELECT OdemeTipi, IslemAdedi, ToplamTutar, CiroOraniYuzde FROM dbo.vw_OdemeTipiOzeti ORDER BY ToplamTutar DESC;");
            Ui.Weights(_gOdeme, ("OdemeTipi", 112), ("IslemAdedi", 112), ("ToplamTutar", 146), ("CiroOraniYuzde", 142));

            return $"Genel Bakış güncellendi · {DateTime.Now:HH:mm:ss}";
        });
    }
}

/// <summary>Solunda renkli şerit bulunan KPI kartı.</summary>
public class KpiCard : Card
{
    private readonly Color _accent;
    private readonly Label _value;

    public KpiCard(string title, Color accent, string caption)
    {
        _accent = accent;
        Padding = new Padding(0);

        Controls.Add(new Label
        {
            Text = title,
            Font = Theme.F(8f, FontStyle.Bold),
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(22, 14)
        });
        _value = new Label
        {
            Text = "—",
            Font = Theme.F(21f, FontStyle.Bold),
            ForeColor = accent,
            AutoSize = true,
            Location = new Point(20, 34)
        };
        Controls.Add(_value);
        Controls.Add(new Label
        {
            Text = caption,
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(22, 76)
        });
    }

    public void SetValue(string value) => _value.Text = value;

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Ui.RoundRect(new Rectangle(10, 16, 5, Height - 32), 3);
        using var brush = new SolidBrush(_accent);
        e.Graphics.FillPath(brush, path);
    }
}
