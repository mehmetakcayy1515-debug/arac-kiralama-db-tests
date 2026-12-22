using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AracKiralamaUI.Pages;

public class BakimPage : PageBase
{
    public override string Key => "bakim";
    public override string Title => "Bakım";

    private readonly DataGridView _grid = Ui.Grid();
    private readonly FlowLayoutPanel _pnlTop = new() { Dock = DockStyle.Top, Height = 46, BackColor = Theme.Bg, WrapContents = false };
    private readonly List<UiButton> _pills = new();
    private UiButton _defaultPill;
    private UiButton _activePill;
    private Func<DataTable> _loader;
    private string _viewName = "Bakım Kayıtları";

    private readonly ComboBox _cboArac = Ui.Combo();
    private readonly DateTimePicker _dtpTarih = Ui.Date();
    private readonly TextBox _txtAciklama = new()
    {
        Width = 300,
        Height = 64,
        Multiline = true,
        Font = Theme.Body,
        BorderStyle = BorderStyle.FixedSingle,
        BackColor = Color.White,
        ForeColor = Theme.Text,
        ScrollBars = ScrollBars.Vertical,
        Margin = new Padding(0, 0, 0, 8)
    };
    private readonly NumericUpDown _numMaliyet = Ui.Money();

    public BakimPage(Action<string> setStatus)
        : base(setStatus, "Bakım", "Bakım kayıtları, maliyetler ve araç bakım durumu (sp_BakimTamamla, trg_Bakim_AfterInsert)")
    {
        // ---------------- sağ form
        var right = PageLayout.RightForm("Yeni Bakım Kaydı", "BakımKayitlari · tetikleyici araç durumunu günceller", out var flow);

        Ui.AddField(flow, "Araç", _cboArac);
        Ui.AddField(flow, "Bakım Tarihi", _dtpTarih);
        Ui.AddField(flow, "Açıklama *", _txtAciklama);
        Ui.AddField(flow, "Maliyet (₺)", _numMaliyet);

        var btnEkle = Ui.Button("＋  Bakım Kaydı Ekle", Theme.Primary, (_, _) => BakimEkle(), 40, 312);
        btnEkle.Margin = new Padding(0, 8, 0, 8);
        flow.Controls.Add(btnEkle);

        flow.Controls.Add(new Label
        {
            Text = "Yeni kayıt 'Tamamlanmadı' olarak eklenir; trg_Bakim_AfterInsert tetikleyicisi aracı bakıma alır.",
            AutoSize = false,
            Width = 304,
            Height = 66,
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            BackColor = Theme.Card,
            Margin = new Padding(0, 2, 0, 0)
        });

        _dtpTarih.Value = DateTime.Today;

        // ---------------- üst sekmeler
        Pill("Bakım Kayıtları", "Bakım Kayıtları",
            () => Db.Query(@"
                SELECT b.BakimID, a.Plaka, b.BakimTarihi, b.Aciklama, b.Maliyet, b.TamamlandiMi, a.Durum AS AracDurumu
                FROM dbo.BakimKayitlari AS b
                INNER JOIN dbo.Araclar AS a ON a.AracID = b.AracID
                ORDER BY b.BakimTarihi DESC, b.BakimID DESC;"));
        Pill("Performans Özeti", "vw_AracPerformansOzeti",
            () => Db.Query("SELECT * FROM dbo.vw_AracPerformansOzeti ORDER BY ToplamBakimMaliyeti DESC, AracID;"));
        Pill("Şube Özeti", "vw_SubeAracOzeti",
            () => Db.Query("SELECT * FROM dbo.vw_SubeAracOzeti;"));

        var btnTamamla = Ui.Button("✔  Bakımı Tamamla", Theme.Success, (_, _) => BakimTamamla(), 32);
        btnTamamla.Margin = new Padding(10, 6, 8, 0);
        _pnlTop.Controls.Add(btnTamamla);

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

    private DataTable LoadGridInner()
    {
        var dt = _loader();
        _grid.DataSource = dt;
        Ui.Weights(_grid, ("BakimID", 42), ("Plaka", 96), ("BakimTarihi", 92), ("Aciklama", 160), ("Maliyet", 84), ("TamamlandiMi", 76), ("AracDurumu", 108));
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

    private void ReloadLookups()
    {
        var dt = Db.Query(@"
            SELECT a.AracID,
                   a.Plaka + '  ·  ' + ISNULL(mk.MarkaAdi + ' ', '') + ISNULL(md.ModelAdi, '') + '  [' + a.Durum + ']' AS Goster
            FROM dbo.Araclar AS a
            LEFT JOIN dbo.AracModelleri AS md ON md.ModelID = a.ModelID
            LEFT JOIN dbo.AracMarkalari AS mk ON mk.MarkaID = md.MarkaID
            ORDER BY a.Plaka;");
        PageLayout.BindCombo(_cboArac, dt, "AracID", "Goster");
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

    private void BakimEkle()
    {
        if (_cboArac.SelectedValue == null)
        {
            Ui.Warn(this, "Araç seçin.");
            return;
        }
        string aciklama = _txtAciklama.Text.Trim();
        if (aciklama.Length == 0)
        {
            Ui.Warn(this, "Bakım açıklaması zorunludur.");
            return;
        }
        int aracId = Convert.ToInt32(_cboArac.SelectedValue);
        decimal maliyet = _numMaliyet.Value;

        Run(() =>
        {
            Db.ExecSql(@"
                INSERT INTO dbo.BakimKayitlari (AracID, BakimTarihi, Aciklama, Maliyet, TamamlandiMi)
                VALUES (@AracID, @BakimTarihi, @Aciklama, @Maliyet, 0);",
                ("@AracID", aracId),
                ("@BakimTarihi", _dtpTarih.Value.Date),
                ("@Aciklama", aciklama),
                ("@Maliyet", maliyet));

            Ui.Info(this, $"Bakım kaydı eklendi.\n\nAraç: #{aracId}\nTarih: {_dtpTarih.Value:dd.MM.yyyy}\nMaliyet: {maliyet:N2} ₺\n\nTetikleyici aracı bakım durumuna aldı.", "Bakım Kaydı Eklendi");
            _txtAciklama.Text = "";
            _numMaliyet.Value = 0;
            ReloadLookups();
            var dt = LoadGridInner();
            return $"Bakım kaydı eklendi · Araç #{aracId} · {dt.Rows.Count} kayıt";
        });
    }

    private void BakimTamamla()
    {
        var id = Ui.SelectedId(_grid, "BakimID");
        if (id == null)
        {
            Ui.Warn(this, "Önce 'Bakım Kayıtları' listesinden bir kayıt seçin.");
            return;
        }
        if (!Ui.Confirm(this, $"Bakım kaydı #{id} tamamlandı olarak işaretlensin mi?\n\ndbo.sp_BakimTamamla çağrılacak."))
            return;

        Run(() =>
        {
            Db.Exec("sp_BakimTamamla", ("@BakimID", id.Value));
            Ui.Info(this, $"Bakım kaydı #{id} tamamlandı olarak işaretlendi.", "Bakım Tamamlandı");
            ReloadLookups();
            var dt = LoadGridInner();
            return $"Bakım #{id} tamamlandı · {dt.Rows.Count} kayıt";
        });
    }
}
