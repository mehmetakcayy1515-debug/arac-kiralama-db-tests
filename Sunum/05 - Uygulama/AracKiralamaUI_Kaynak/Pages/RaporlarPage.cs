using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AracKiralamaUI.Pages;

public class RaporlarPage : PageBase
{
    public override string Key => "raporlar";
    public override string Title => "Raporlar";

    private readonly DataGridView _grid = Ui.Grid();
    private readonly Label _lblSql = new()
    {
        Dock = DockStyle.Fill,
        BackColor = Color.FromArgb(238, 242, 255),
        ForeColor = Color.FromArgb(55, 48, 163),
        Font = new Font("Consolas", 9f),
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(12, 0, 0, 0),
        AutoEllipsis = true,
        Text = "SQL ▸ bir rapor seçin"
    };
    private readonly Label _lblTitle = new()
    {
        Text = "Rapor Sonucu",
        Dock = DockStyle.Top,
        Height = 34,
        Font = Theme.H3,
        ForeColor = Theme.Text,
        TextAlign = ContentAlignment.MiddleLeft
    };
    private readonly List<UiButton> _pills = new();
    private UiButton _activePill;
    private Action _defaultShow;
    private Action _currentShow;

    public RaporlarPage(Action<string> setStatus)
        : base(setStatus, "Raporlar", "Saklı yordam raporları (sp_RaporGetir) ve özet görünümler tek ekranda")
    {
        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 136,
            BackColor = Theme.Bg,
            WrapContents = true,
            AutoScroll = false
        };

        // ---- sp_RaporGetir kodları
        Report(toolbar, "📊 Filo Panosu", "Filo Durum Panosu", "EXEC dbo.sp_RaporGetir @RaporKod = N'FILO_PANOSU'",
            () => Db.Sp("sp_RaporGetir", ("@RaporKod", "FILO_PANOSU")));
        Report(toolbar, "🔄 Operasyon Akışı", "Günlük Operasyon Akışı", "EXEC dbo.sp_RaporGetir @RaporKod = N'OPERASYON_AKISI'",
            () => Db.Sp("sp_RaporGetir", ("@RaporKod", "OPERASYON_AKISI")));
        Report(toolbar, "🚨 Operasyon Radarı", "Operasyon Radarı", "EXEC dbo.sp_RaporGetir @RaporKod = N'OPERASYON_RADAR'",
            () => Db.Sp("sp_RaporGetir", ("@RaporKod", "OPERASYON_RADAR")));
        Report(toolbar, "💳 Ödeme Tipi", "Ödeme Tipi Özeti", "EXEC dbo.sp_RaporGetir @RaporKod = N'ODEME_TIPI'",
            () => Db.Sp("sp_RaporGetir", ("@RaporKod", "ODEME_TIPI")));
        Report(toolbar, "💰 Net Kâr", "Net Kâr Özeti", "EXEC dbo.sp_RaporGetir @RaporKod = N'NET_KAR'",
            () => Db.Sp("sp_RaporGetir", ("@RaporKod", "NET_KAR")));
        Report(toolbar, "🏆 En Pahalı Araçlar", "En Pahalı Araçlar (Top 10)", "EXEC dbo.sp_RaporGetir @RaporKod = N'EN_PAHALI_ARAC'",
            () => Db.Sp("sp_RaporGetir", ("@RaporKod", "EN_PAHALI_ARAC")));
        Report(toolbar, "👑 En Çok Kiralayan Müşteriler", "En Çok Kiralayan Müşteriler (Top 10)", "EXEC dbo.sp_RaporGetir @RaporKod = N'EN_COK_MUSTERI'",
            () => Db.Sp("sp_RaporGetir", ("@RaporKod", "EN_COK_MUSTERI")));

        // ---- görünümler
        Report(toolbar, "Finans Özeti", "Finans Özeti", "SELECT * FROM dbo.vw_FinansOzeti",
            () => Db.Query("SELECT * FROM dbo.vw_FinansOzeti;"));
        Report(toolbar, "Aylık Gelir", "Aylık Gelir Özeti", "SELECT * FROM dbo.vw_AylikGelirOzeti",
            () => Db.Query("SELECT * FROM dbo.vw_AylikGelirOzeti ORDER BY Yil DESC, Ay DESC;"));
        Report(toolbar, "Şube Performansı", "Şube Performansı", "SELECT * FROM dbo.vw_SubePerformans",
            () => Db.Query("SELECT * FROM dbo.vw_SubePerformans;"));
        Report(toolbar, "Gecikmiş Kiralamalar", "Gecikmiş Kiralamalar", "SELECT * FROM dbo.vw_GecikmisKiralamalar",
            () => Db.Query("SELECT * FROM dbo.vw_GecikmisKiralamalar ORDER BY GecikmeGunu DESC;"));
        Report(toolbar, "Geciken Kiralamalar", "Geciken Kiralamalar (ID'li)", "SELECT * FROM dbo.vw_GecikenKiralamalar",
            () => Db.Query("SELECT * FROM dbo.vw_GecikenKiralamalar ORDER BY GecikmeGunu DESC;"));
        Report(toolbar, "Müsait Araçlar", "Müsait Araçlar", "SELECT * FROM dbo.vw_MusaitAraclar",
            () => Db.Query("SELECT * FROM dbo.vw_MusaitAraclar ORDER BY GunlukUcret DESC;"));
        Report(toolbar, "Kiralama Detay", "Kiralama Detay", "SELECT * FROM dbo.vw_KiralamaDetay",
            () => Db.Query("SELECT * FROM dbo.vw_KiralamaDetay ORDER BY KiralamaID DESC;"));
        Report(toolbar, "Sistem Özeti", "Sistem Özeti", "SELECT * FROM dbo.vw_SonSistemOzeti",
            () => Db.Query("SELECT * FROM dbo.vw_SonSistemOzeti;"));

        var sqlWrap = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Theme.Bg, Padding = new Padding(0, 4, 0, 8) };
        sqlWrap.Controls.Add(_lblSql);

        var card = new Card { Padding = new Padding(14, 10, 14, 14), Dock = DockStyle.Fill };
        card.Controls.Add(_grid);
        card.Controls.Add(_lblTitle);

        Body.Controls.Add(card);
        Body.Controls.Add(sqlWrap);
        Body.Controls.Add(toolbar);
    }

    private void Report(FlowLayoutPanel toolbar, string pillText, string title, string sqlText, Func<DataTable> loader)
    {
        UiButton btn = null;
        void Show()
        {
            SetActive(btn);
            _currentShow = Show;
            Run(() =>
            {
                var dt = loader();
                _grid.DataSource = dt;
                _lblTitle.Text = title;
                _lblSql.Text = "SQL ▸ " + sqlText;
                return $"{title} · {dt.Rows.Count} kayıt";
            });
        }
        btn = Ui.GhostButton(pillText, (_, _) => Show(), 32);
        btn.Margin = new Padding(0, 6, 6, 0);
        _pills.Add(btn);
        toolbar.Controls.Add(btn);
        _defaultShow ??= Show;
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
        (_currentShow ?? _defaultShow)?.Invoke();
    }
}
