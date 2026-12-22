using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace AracKiralamaUI.Pages;

public class RezervasyonlarPage : PageBase
{
    public override string Key => "rezervasyonlar";
    public override string Title => "Rezervasyonlar";

    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly DataGridView _grid = Ui.Grid();
    private readonly FlowLayoutPanel _pnlActions = new() { Dock = DockStyle.Top, Height = 48, BackColor = Theme.Bg, WrapContents = false };

    private readonly ComboBox _cboMusteri = Ui.Combo();
    private readonly ComboBox _cboArac = Ui.Combo();
    private readonly ComboBox _cboSube = Ui.Combo();
    private readonly DateTimePicker _dtpBas = Ui.Date(142);
    private readonly DateTimePicker _dtpBit = Ui.Date(142);
    private readonly ComboBox _cboPersonel = Ui.Combo(240);
    private readonly Label _lblTahmin = new()
    {
        AutoSize = false,
        Width = 300,
        Height = 34,
        Font = Theme.Small,
        ForeColor = Theme.Muted,
        BackColor = Theme.Card,
        Margin = new Padding(0, 0, 0, 6)
    };
    private DataTable _aracLookup;
    private bool _formLoading;

    public RezervasyonlarPage(Action<string> setStatus)
        : base(setStatus, "Rezervasyonlar", "Rezervasyon oluşturma, kiralamaya dönüştürme ve iptal işlemleri")
    {
        // ---------------- sağ form
        var right = PageLayout.RightForm("Yeni Rezervasyon", "dbo.sp_RezervasyonOlustur", out var flow);

        Ui.AddField(flow, "Müşteri", _cboMusteri);
        Ui.AddField(flow, "Araç", _cboArac);

        var dateRow = new FlowLayoutPanel
        {
            Width = 304,
            Height = 68,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Theme.Card,
            Margin = new Padding(0, 0, 0, 2)
        };
        var col1 = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, Width = 150, Height = 66, BackColor = Theme.Card, Margin = Padding.Empty };
        col1.Controls.Add(Ui.FieldLabel("Başlangıç Tarihi"));
        _dtpBas.Margin = Padding.Empty;
        col1.Controls.Add(_dtpBas);
        var col2 = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, Width = 150, Height = 66, BackColor = Theme.Card, Margin = Padding.Empty };
        col2.Controls.Add(Ui.FieldLabel("Bitiş Tarihi"));
        _dtpBit.Margin = Padding.Empty;
        col2.Controls.Add(_dtpBit);
        dateRow.Controls.Add(col1);
        dateRow.Controls.Add(col2);
        flow.Controls.Add(dateRow);

        Ui.AddField(flow, "Şube", _cboSube);

        flow.Controls.Add(_lblTahmin);

        var btnOlustur = Ui.Button("Rezervasyon Oluştur", Theme.Primary, (_, _) => RezervasyonOlustur(), 40, 312);
        btnOlustur.Margin = new Padding(0, 6, 0, 8);
        flow.Controls.Add(btnOlustur);

        _dtpBas.Value = DateTime.Today.AddDays(1);
        _dtpBit.Value = DateTime.Today.AddDays(4);
        _cboArac.SelectedIndexChanged += (_, _) => UpdateTahmin();
        _dtpBas.ValueChanged += (_, _) => UpdateTahmin();
        _dtpBit.ValueChanged += (_, _) => UpdateTahmin();

        // ---------------- işlem çubuğu
        _cboPersonel.Margin = new Padding(0, 6, 8, 0);
        _pnlActions.Controls.Add(new Label { Text = "Personel:", AutoSize = true, Font = Theme.Small, ForeColor = Theme.Muted, Margin = new Padding(0, 11, 4, 0) });
        _pnlActions.Controls.Add(_cboPersonel);
        var btnCevir = Ui.Button("→  Kiralamaya Çevir", Theme.Success, (_, _) => KiralamayaCevir(), 34);
        btnCevir.Margin = new Padding(0, 4, 8, 0);
        _pnlActions.Controls.Add(btnCevir);
        var btnIptal = Ui.Button("✖  İptal Et", Theme.Danger, (_, _) => RezervasyonIptal(), 34);
        btnIptal.Margin = new Padding(0, 4, 8, 0);
        _pnlActions.Controls.Add(btnIptal);

        Body.Controls.Add(_grid);
        Body.Controls.Add(_pnlActions);
        Body.Controls.Add(right);
    }

    private void ReloadLookups()
    {
        _formLoading = true;
        try
        {
            var m = Db.Query("SELECT MusteriID, AdSoyad + '  (#' + CAST(MusteriID AS VARCHAR(10)) + ')' AS Goster FROM dbo.Musteriler ORDER BY AdSoyad;");
            PageLayout.BindCombo(_cboMusteri, m, "MusteriID", "Goster");

            _aracLookup = Db.Query(@"
                SELECT a.AracID, a.GunlukUcret,
                       a.Plaka + '  ·  ' + ISNULL(mk.MarkaAdi + ' ', '') + ISNULL(md.ModelAdi, '') + '  [' + a.Durum + ']' AS Goster
                FROM dbo.Araclar AS a
                LEFT JOIN dbo.AracModelleri AS md ON md.ModelID = a.ModelID
                LEFT JOIN dbo.AracMarkalari AS mk ON mk.MarkaID = md.MarkaID
                ORDER BY a.Plaka;");
            PageLayout.BindCombo(_cboArac, _aracLookup, "AracID", "Goster");

            var s = Db.Query("SELECT SubeID, SubeAdi + '  ·  ' + Sehir AS Goster FROM dbo.Subeler ORDER BY SubeAdi;");
            PageLayout.BindCombo(_cboSube, s, "SubeID", "Goster");

            var p = Db.Query("SELECT PersonelID, AdSoyad + '  ·  ' + Gorev AS Goster FROM dbo.Personel ORDER BY AdSoyad;");
            PageLayout.BindCombo(_cboPersonel, p, "PersonelID", "Goster");
        }
        finally
        {
            _formLoading = false;
        }
        UpdateTahmin();
    }

    private void UpdateTahmin()
    {
        if (_formLoading || _aracLookup == null || _cboArac.SelectedValue == null) return;
        try
        {
            int id = Convert.ToInt32(_cboArac.SelectedValue);
            decimal ucret = 0;
            foreach (DataRow r in _aracLookup.Rows)
                if (Convert.ToInt32(r["AracID"]) == id) { ucret = Convert.ToDecimal(r["GunlukUcret"]); break; }
            if (ucret <= 0) return;
            int gun = Math.Max(1, (int)(_dtpBit.Value.Date - _dtpBas.Value.Date).TotalDays);
            _lblTahmin.Text = $"Tahmini tutar: {gun} gün × {ucret.ToString("N2", Tr)} ₺ = {(gun * ucret).ToString("N2", Tr)} ₺";
        }
        catch { /* önemsiz */ }
    }

    public override void RefreshData()
    {
        Run(() =>
        {
            ReloadLookups();
            var dt = ReloadGrid();
            return $"Rezervasyonlar · {dt.Rows.Count} kayıt";
        });
    }

    private DataTable ReloadGrid()
    {
        var dt = Db.Sp("sp_RezervasyonListele");
        _grid.DataSource = dt;
        Ui.Weights(_grid,
            ("RezervasyonID", 78), ("AracID", 0), ("Plaka", 100), ("MusteriID", 0), ("AdSoyad", 140),
            ("BaslangicTarihi", 98), ("BitisTarihi", 98), ("TahminiTutar", 110), ("Durum", 100));
        return dt;
    }

    private void RezervasyonOlustur()
    {
        if (_cboMusteri.SelectedValue == null || _cboArac.SelectedValue == null || _cboSube.SelectedValue == null)
        {
            Ui.Warn(this, "Lütfen müşteri, araç ve şube alanlarını doldurun.");
            return;
        }
        if (_dtpBit.Value.Date <= _dtpBas.Value.Date)
        {
            Ui.Warn(this, "Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");
            return;
        }

        int musteriId = Convert.ToInt32(_cboMusteri.SelectedValue);
        int aracId = Convert.ToInt32(_cboArac.SelectedValue);
        int subeId = Convert.ToInt32(_cboSube.SelectedValue);

        Run(() =>
        {
            var dt = Db.Sp("sp_RezervasyonOlustur",
                ("@MusteriID", musteriId),
                ("@AracID", aracId),
                ("@SubeID", subeId),
                ("@BaslangicTarihi", _dtpBas.Value.Date),
                ("@BitisTarihi", _dtpBit.Value.Date));
            if (dt.Rows.Count > 0)
            {
                var r = dt.Rows[0];
                Ui.Info(this,
                    $"Rezervasyon oluşturuldu.\n\nRezervasyon ID: {r["YeniRezervasyonID"]}\nGün sayısı: {r["GunSayisi"]}\nTahmini tutar: {Convert.ToDecimal(r["TahminiTutar"]).ToString("N2", Tr)} ₺\nDurum: Onaylandı",
                    "Rezervasyon Oluşturuldu");
            }
            var g = ReloadGrid();
            UpdateTahmin();
            return $"Rezervasyon oluşturuldu · {g.Rows.Count} kayıt";
        });
    }

    private void KiralamayaCevir()
    {
        var id = Ui.SelectedId(_grid, "RezervasyonID");
        if (id == null)
        {
            Ui.Warn(this, "Önce listeden bir rezervasyon seçin.");
            return;
        }
        if (_cboPersonel.SelectedValue == null)
        {
            Ui.Warn(this, "Personel seçin.");
            return;
        }
        int personelId = Convert.ToInt32(_cboPersonel.SelectedValue);
        if (!Ui.Confirm(this, $"Rezervasyon #{id} kiralamaya dönüştürülsün mü?\n\ndbo.sp_RezervasyonuKiralamayaCevir çağrılacak."))
            return;

        Run(() =>
        {
            Db.Exec("sp_RezervasyonuKiralamayaCevir", ("@RezervasyonID", id.Value), ("@PersonelID", personelId));
            Ui.Info(this, $"Rezervasyon #{id} kiralamaya dönüştürüldü.\nYeni kiralama 'Aktif' durumunda oluşturuldu.", "Kiralamaya Dönüştürüldü");
            ReloadLookups();
            var g = ReloadGrid();
            return $"Rezervasyon #{id} kiralamaya dönüştürüldü · {g.Rows.Count} kayıt";
        });
    }

    private void RezervasyonIptal()
    {
        var id = Ui.SelectedId(_grid, "RezervasyonID");
        if (id == null)
        {
            Ui.Warn(this, "Önce listeden bir rezervasyon seçin.");
            return;
        }
        if (!Ui.Confirm(this, $"Rezervasyon #{id} iptal edilsin mi?\n\ndbo.sp_RezervasyonIptalEt çağrılacak."))
            return;

        Run(() =>
        {
            Db.Sp("sp_RezervasyonIptalEt", ("@RezervasyonID", id.Value));
            Ui.Info(this, $"Rezervasyon #{id} iptal edildi.", "Rezervasyon İptal Edildi");
            var g = ReloadGrid();
            return $"Rezervasyon #{id} iptal edildi · {g.Rows.Count} kayıt";
        });
    }
}
