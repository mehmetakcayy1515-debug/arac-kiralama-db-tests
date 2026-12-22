using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AracKiralamaUI.Pages;

public class MusterilerPage : PageBase
{
    public override string Key => "musteriler";
    public override string Title => "Müşteriler";

    private readonly DataGridView _grid = Ui.Grid();
    private readonly TextBox _txtArama = Ui.TextBox(220, "Ad soyad veya telefon ara...");
    private readonly Label _lblSelected = new()
    {
        Text = "Seçili müşteri: —",
        AutoSize = true,
        Font = Theme.SmallBold,
        ForeColor = Theme.Muted,
        Margin = new Padding(6, 11, 0, 0)
    };

    private readonly TextBox _txtAd = Ui.TextBox();
    private readonly TextBox _txtTc = Ui.TextBox();
    private readonly TextBox _txtEhliyet = Ui.TextBox();
    private readonly TextBox _txtTel = Ui.TextBox();
    private readonly TextBox _txtEposta = Ui.TextBox();

    private int? _selectedId;
    private bool _loadingGrid;

    public MusterilerPage(Action<string> setStatus)
        : base(setStatus, "Müşteriler", "Müşteri arama ve ekleme / güncelleme / silme işlemleri (sp_MusteriEkle, sp_MusteriGuncelle, sp_MusteriSil)")
    {
        // ---------------- sağ form
        var right = PageLayout.RightForm("Müşteri İşlemleri", "CRUD · saklı yordamlar ile", out var flow);

        Ui.AddField(flow, "Ad Soyad *", _txtAd);
        Ui.AddField(flow, "TC Kimlik No (11 hane) *", _txtTc);
        Ui.AddField(flow, "Ehliyet No *", _txtEhliyet);
        Ui.AddField(flow, "Telefon *", _txtTel);
        Ui.AddField(flow, "E-posta", _txtEposta);

        var btnEkle = Ui.Button("＋  Müşteri Ekle", Theme.Success, (_, _) => MusteriEkle(), 38, 312);
        btnEkle.Margin = new Padding(0, 8, 0, 6);
        flow.Controls.Add(btnEkle);

        var btnGuncelle = Ui.Button("✎  Güncelle (Seçili)", Theme.Primary, (_, _) => MusteriGuncelle(), 38, 312);
        btnGuncelle.Margin = new Padding(0, 0, 0, 6);
        flow.Controls.Add(btnGuncelle);

        var btnSil = Ui.Button("🗑  Sil (Seçili)", Theme.Danger, (_, _) => MusteriSil(), 38, 312);
        btnSil.Margin = new Padding(0, 0, 0, 8);
        flow.Controls.Add(btnSil);

        flow.Controls.Add(new Label
        {
            Text = "Not: Güncelleme işlemi yalnızca telefon ve e-posta alanlarını değiştirir.\nSilme işlemi, kiralaması olan müşterilerde kısıtlamaya takılabilir.",
            AutoSize = false,
            Width = 304,
            Height = 74,
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            BackColor = Theme.Card,
            Margin = new Padding(0, 4, 0, 0)
        });

        // ---------------- arama çubuğu
        var row = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, BackColor = Theme.Bg, WrapContents = false };
        _txtArama.Margin = new Padding(0, 5, 8, 0);
        var btnAra = Ui.GhostButton("🔍  Ara", (_, _) => LoadGrid(), 34);
        btnAra.Margin = new Padding(0, 4, 8, 0);
        var btnTemizle = Ui.GhostButton("Temizle", (_, _) => { _txtArama.Text = ""; LoadGrid(); }, 34);
        btnTemizle.Margin = new Padding(0, 4, 8, 0);
        row.Controls.Add(_txtArama);
        row.Controls.Add(btnAra);
        row.Controls.Add(btnTemizle);
        row.Controls.Add(_lblSelected);

        _grid.SelectionChanged += (_, _) => FillFromSelection();

        Body.Controls.Add(_grid);
        Body.Controls.Add(row);
        Body.Controls.Add(right);
    }

    public override void RefreshData() => LoadGrid();

    private void LoadGrid()
    {
        Run(() =>
        {
            LoadGridCore();
            return $"Müşteriler · {_grid.Rows.Count} kayıt";
        });
    }

    private void FillFromSelection()
    {
        if (_loadingGrid) return;
        var id = Ui.SelectedId(_grid, "MusteriID");
        _selectedId = id;
        _lblSelected.Text = id == null ? "Seçili müşteri: —" : $"Seçili müşteri: #{id}";
        if (id == null) return;

        var row = _grid.CurrentRow;
        _txtAd.Text = row.Cells["AdSoyad"].Value?.ToString() ?? "";
        _txtTc.Text = row.Cells["TC_Kimlik"].Value?.ToString() ?? "";
        _txtEhliyet.Text = row.Cells["EhliyetNo"].Value?.ToString() ?? "";
        _txtTel.Text = row.Cells["Telefon"].Value?.ToString() ?? "";
        _txtEposta.Text = row.Cells["Eposta"].Value?.ToString() ?? "";
    }

    private void MusteriEkle()
    {
        string ad = _txtAd.Text.Trim();
        string tc = _txtTc.Text.Trim();
        string ehliyet = _txtEhliyet.Text.Trim();
        string tel = _txtTel.Text.Trim();
        string eposta = _txtEposta.Text.Trim();

        if (ad.Length == 0 || tc.Length == 0 || ehliyet.Length == 0 || tel.Length == 0)
        {
            Ui.Warn(this, "Ad Soyad, TC Kimlik, Ehliyet No ve Telefon zorunludur.");
            return;
        }
        if (tc.Length != 11)
        {
            Ui.Warn(this, "TC Kimlik No 11 haneli olmalıdır.");
            return;
        }

        Run(() =>
        {
            Db.Exec("sp_MusteriEkle",
                ("@AdSoyad", ad),
                ("@TC_Kimlik", tc),
                ("@EhliyetNo", ehliyet),
                ("@Telefon", tel),
                ("@Eposta", eposta.Length == 0 ? null : eposta));
            Ui.Info(this, $"{ad} adlı müşteri eklendi.", "Müşteri Eklendi");
            LoadGridCore();
            return $"Müşteri eklendi: {ad} · {_grid.Rows.Count} kayıt";
        });
    }

    private void MusteriGuncelle()
    {
        if (_selectedId == null)
        {
            Ui.Warn(this, "Önce listeden güncellenecek müşteriyi seçin.");
            return;
        }
        if (_txtTel.Text.Trim().Length == 0)
        {
            Ui.Warn(this, "Telefon alanı boş olamaz.");
            return;
        }
        int id = _selectedId.Value;
        string tel = _txtTel.Text.Trim();
        string eposta = _txtEposta.Text.Trim();
        string ad = _txtAd.Text.Trim();

        Run(() =>
        {
            Db.Exec("sp_MusteriGuncelle", ("@MusteriID", id), ("@Telefon", tel), ("@Eposta", eposta.Length == 0 ? null : eposta));
            Ui.Info(this, $"Müşteri #{id} güncellendi.\nTelefon: {tel}\nE-posta: {(eposta.Length == 0 ? "—" : eposta)}", "Müşteri Güncellendi");
            LoadGridCore();
            return $"Müşteri #{id} güncellendi";
        });
    }

    private void MusteriSil()
    {
        if (_selectedId == null)
        {
            Ui.Warn(this, "Önce listeden silinecek müşteriyi seçin.");
            return;
        }
        int id = _selectedId.Value;
        string ad = _txtAd.Text.Trim();
        if (!Ui.Confirm(this, $"Müşteri #{id} ({ad}) silinsin mi?\n\ndbo.sp_MusteriSil çağrılacak.")) return;

        Run(() =>
        {
            Db.Exec("sp_MusteriSil", ("@MusteriID", id));
            Ui.Info(this, $"Müşteri #{id} silindi.", "Müşteri Silindi");
            LoadGridCore();
            return $"Müşteri #{id} silindi · {_grid.Rows.Count} kayıt";
        });
    }

    /// <summary>Hata yönetimi zaten Run içinde yapıldığında grid'i yeniler (iç çağrı).</summary>
    private void LoadGridCore()
    {
        object arama = string.IsNullOrWhiteSpace(_txtArama.Text) ? DBNull.Value : _txtArama.Text.Trim();
        _loadingGrid = true;
        try
        {
            var dt = Db.Query(@"
                SELECT MusteriID, AdSoyad, TC_Kimlik, EhliyetNo, Telefon, Eposta
                FROM dbo.Musteriler
                WHERE (@Arama IS NULL OR AdSoyad LIKE N'%' + @Arama + N'%' OR Telefon LIKE N'%' + @Arama + N'%')
                ORDER BY MusteriID DESC;", ("@Arama", arama));
            _grid.DataSource = dt;
            Ui.Weights(_grid, ("MusteriID", 42), ("AdSoyad", 140), ("TC_Kimlik", 112), ("EhliyetNo", 95), ("Telefon", 108), ("Eposta", 185));
            if (dt.Rows.Count > 0)
            {
                _grid.CurrentCell = _grid.Rows[0].Cells[0];
                _grid.Rows[0].Selected = true;
            }
        }
        finally
        {
            _loadingGrid = false;
        }
        FillFromSelection();
    }
}
