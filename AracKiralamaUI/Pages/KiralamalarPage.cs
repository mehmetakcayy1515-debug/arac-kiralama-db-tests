using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace AracKiralamaUI.Pages;

public class KiralamalarPage : PageBase
{
    public override string Key => "kiralamalar";
    public override string Title => "Kiralamalar";

    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly DataGridView _grid = Ui.Grid();
    private readonly FlowLayoutPanel _pnlFilters = new() { Dock = DockStyle.Top, Height = 46, BackColor = Theme.Bg, WrapContents = false };
    private readonly FlowLayoutPanel _pnlActions = new() { Dock = DockStyle.Top, Height = 48, BackColor = Theme.Bg, WrapContents = false };
    private readonly Dictionary<UiButton, string> _filterPills = new();
    private UiButton _activeFilter;
    private string _activeDurum;
    private bool _filtersBuilt;

    // ---- seçili kiralama işlemleri
    private readonly DateTimePicker _dtpTeslim = Ui.Date(108);
    private readonly NumericUpDown _numEkGun = new()
    {
        Width = 58,
        Minimum = 1,
        Maximum = 30,
        Value = 1,
        Font = Theme.Body,
        TextAlign = HorizontalAlignment.Right,
        BorderStyle = BorderStyle.FixedSingle,
        Margin = new Padding(0, 7, 6, 0)
    };

    public KiralamalarPage(Action<string> setStatus)
        : base(setStatus, "Kiralamalar", "Kiralama listesi, çakışma kontrollü yeni kiralama, süre uzatma ve tamamlama işlemleri")
    {
        _dtpTeslim.Value = DateTime.Today;
        _dtpTeslim.Margin = new Padding(0, 6, 8, 0);

        // ---------------- işlem çubuğu (seçili kiralama + yeni kiralama)
        _pnlActions.Controls.Add(new Label { Text = "Teslim:", AutoSize = true, Font = Theme.Small, ForeColor = Theme.Muted, Margin = new Padding(0, 11, 4, 0) });
        _pnlActions.Controls.Add(_dtpTeslim);
        var btnTamamla = Ui.Button("✔  Tamamla", Theme.Primary, (_, _) => KiralamayiTamamla(), 34);
        btnTamamla.Margin = new Padding(0, 4, 14, 0);
        _pnlActions.Controls.Add(btnTamamla);
        _pnlActions.Controls.Add(new Label { Text = "Ek gün:", AutoSize = true, Font = Theme.Small, ForeColor = Theme.Muted, Margin = new Padding(0, 11, 4, 0) });
        _pnlActions.Controls.Add(_numEkGun);
        var btnUzat = Ui.Button("＋  Uzat", Theme.Violet, (_, _) => SureUzat(), 34);
        btnUzat.Margin = new Padding(0, 4, 22, 0);
        _pnlActions.Controls.Add(btnUzat);
        var btnYeni = Ui.Button("＋  Yeni Kiralama", Theme.Success, (_, _) => YeniKiralamaDialog(), 34);
        btnYeni.Margin = new Padding(0, 4, 8, 0);
        _pnlActions.Controls.Add(btnYeni);

        Body.Controls.Add(_grid);
        Body.Controls.Add(_pnlActions);
        Body.Controls.Add(_pnlFilters);
    }

    // ------------------------------------------------------------------ filtreler
    private void BuildFilterPills()
    {
        _pnlFilters.Controls.Clear();
        _filterPills.Clear();

        UiButton Make(string text, string durum)
        {
            UiButton b = null;
            b = Ui.GhostButton(text, (_, _) =>
            {
                SetActiveFilter(b);
                _activeDurum = durum;
                Run(() =>
                {
                    var dt = ReloadGrid();
                    return $"Kiralamalar · {durum ?? "Tümü"} · {dt.Rows.Count} kayıt";
                });
            }, 32);
            b.Margin = new Padding(0, 6, 6, 0);
            _filterPills[b] = durum;
            return b;
        }

        _pnlFilters.Controls.Add(new Label { Text = "Durum:", AutoSize = true, Font = Theme.SmallBold, ForeColor = Theme.Muted, Margin = new Padding(0, 14, 6, 0) });
        var tumu = Make("Tümü", null);
        _pnlFilters.Controls.Add(tumu);

        var dt = Db.Query("SELECT DISTINCT Durum FROM dbo.Kiralamalar ORDER BY Durum;");
        foreach (DataRow r in dt.Rows)
        {
            var d = r[0]?.ToString();
            if (!string.IsNullOrWhiteSpace(d))
                _pnlFilters.Controls.Add(Make(d, d));
        }

        UiButton target = tumu;
        if (_activeDurum != null)
            foreach (var (b, d) in _filterPills)
                if (d == _activeDurum) { target = b; break; }
        _activeDurum = _filterPills[target];
        SetActiveFilter(target);
        _filtersBuilt = true;
    }

    private void SetActiveFilter(UiButton active)
    {
        _activeFilter = active;
        foreach (var (b, _) in _filterPills)
        {
            bool on = b == active;
            b.SetColors(on ? Theme.Primary : Color.FromArgb(226, 232, 240), on ? Color.White : Color.FromArgb(51, 65, 85));
        }
    }

    // ------------------------------------------------------------------ veri
    private DataTable ReloadGrid()
    {
        object durum = (object)_activeDurum ?? DBNull.Value;
        var dt = Db.Sp("sp_KiralamaListele", ("@DurumFiltre", durum));
        _grid.DataSource = dt;
        Ui.Weights(_grid,
            ("KiralamaID", 72), ("Plaka", 88), ("MusteriAdSoyad", 140), ("Telefon", 98),
            ("BaslangicTarihi", 96), ("BitisTarihi", 88), ("ToplamTutar", 94), ("OdemeTipi", 74), ("Durum", 92));
        return dt;
    }

    public override void RefreshData()
    {
        Run(() =>
        {
            if (!_filtersBuilt) BuildFilterPills();
            var dt = ReloadGrid();
            return $"Kiralamalar · {_activeDurum ?? "Tümü"} · {dt.Rows.Count} kayıt";
        });
    }

    // ------------------------------------------------------------------ yeni kiralama (modal form)
    private void YeniKiralamaDialog()
    {
        DataTable musteri, arac, personel, sube;
        try
        {
            musteri = Db.Query("SELECT MusteriID, AdSoyad + '  (#' + CAST(MusteriID AS VARCHAR(10)) + ')' AS Goster FROM dbo.Musteriler ORDER BY AdSoyad;");
            arac = Db.Query(@"
                SELECT a.AracID, a.GunlukUcret,
                       a.Plaka + '  ·  ' + ISNULL(mk.MarkaAdi + ' ', '') + ISNULL(md.ModelAdi, '') + '  [' + a.Durum + ']' AS Goster
                FROM dbo.Araclar AS a
                LEFT JOIN dbo.AracModelleri AS md ON md.ModelID = a.ModelID
                LEFT JOIN dbo.AracMarkalari AS mk ON mk.MarkaID = md.MarkaID
                ORDER BY a.Plaka;");
            personel = Db.Query("SELECT PersonelID, AdSoyad + '  ·  ' + Gorev AS Goster FROM dbo.Personel ORDER BY AdSoyad;");
            sube = Db.Query("SELECT SubeID, SubeAdi + '  ·  ' + Sehir AS Goster FROM dbo.Subeler ORDER BY SubeAdi;");
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            SetStatus(ShowSqlError(this, ex).Replace("\n", " "));
            return;
        }
        catch (Exception ex)
        {
            Ui.Warn(this, ex.Message);
            return;
        }

        using var dlg = new Form
        {
            Text = "Yeni Kiralama — AracKiralama14DB",
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.CenterParent,
            BackColor = Theme.Card,
            Font = Theme.Body,
            ClientSize = new Size(448, 668)
        };

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Theme.Card,
            Padding = new Padding(26, 18, 22, 14)
        };

        flow.Controls.Add(new Label
        {
            Text = "Yeni Kiralama",
            Font = Theme.F(15f, FontStyle.Bold),
            ForeColor = Theme.Text,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 0)
        });
        flow.Controls.Add(new Label
        {
            Text = "dbo.sp_KiralamaEkle · çakışma kontrollü kiralama oluşturur",
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 10)
        });

        var cboMusteri = Ui.Combo();
        var cboArac = Ui.Combo();
        var cboPersonel = Ui.Combo();
        var cboSube = Ui.Combo();
        var cboOdeme = Ui.Combo();
        cboOdeme.Items.AddRange(new object[] { "Nakit", "Kart" });
        cboOdeme.SelectedIndex = 0;

        var dtpBas = Ui.Date(142);
        var dtpBit = Ui.Date(142);
        var numTutar = Ui.Money();
        var lblHesap = new Label
        {
            AutoSize = false,
            Width = 300,
            Height = 34,
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            BackColor = Theme.Card,
            Margin = new Padding(0, 0, 0, 6)
        };

        Ui.AddField(flow, "Müşteri", cboMusteri);
        Ui.AddField(flow, "Araç", cboArac);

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
        dtpBas.Margin = Padding.Empty;
        col1.Controls.Add(dtpBas);
        var col2 = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, Width = 150, Height = 66, BackColor = Theme.Card, Margin = Padding.Empty };
        col2.Controls.Add(Ui.FieldLabel("Bitiş Tarihi"));
        dtpBit.Margin = Padding.Empty;
        col2.Controls.Add(dtpBit);
        dateRow.Controls.Add(col1);
        dateRow.Controls.Add(col2);
        flow.Controls.Add(dateRow);

        Ui.AddField(flow, "Personel", cboPersonel);
        Ui.AddField(flow, "Şube (Alış = Teslim)", cboSube);
        Ui.AddField(flow, "Toplam Tutar (₺)", numTutar);
        flow.Controls.Add(lblHesap);
        Ui.AddField(flow, "Ödeme Tipi", cboOdeme);

        var btnEkle = Ui.Button("Kiralamayı Oluştur", Theme.Success, null, 42, 312);
        btnEkle.Margin = new Padding(0, 8, 0, 4);
        flow.Controls.Add(btnEkle);

        var btnVazgec = Ui.GhostButton("Vazgeç", null, 34);
        btnVazgec.Width = 312;
        btnVazgec.Margin = new Padding(0, 0, 0, 6);
        flow.Controls.Add(btnVazgec);

        dtpBas.Value = DateTime.Today;
        dtpBit.Value = DateTime.Today.AddDays(2);

        PageLayout.BindCombo(cboMusteri, musteri, "MusteriID", "Goster");
        PageLayout.BindCombo(cboArac, arac, "AracID", "Goster");
        PageLayout.BindCombo(cboPersonel, personel, "PersonelID", "Goster");
        PageLayout.BindCombo(cboSube, sube, "SubeID", "Goster");

        void UpdateTutar()
        {
            if (cboArac.SelectedValue == null) return;
            try
            {
                int id = Convert.ToInt32(cboArac.SelectedValue);
                decimal ucret = 0;
                foreach (DataRow r in arac.Rows)
                {
                    if (Convert.ToInt32(r["AracID"]) == id)
                    {
                        ucret = Convert.ToDecimal(r["GunlukUcret"]);
                        break;
                    }
                }
                if (ucret <= 0) return;
                int gun = Math.Max(1, (int)(dtpBit.Value.Date - dtpBas.Value.Date).TotalDays);
                decimal toplam = gun * ucret;
                numTutar.Value = Math.Min(numTutar.Maximum, Math.Max(numTutar.Minimum, toplam));
                lblHesap.Text = $"{gun} gün × {ucret.ToString("N2", Tr)} ₺ = {toplam.ToString("N2", Tr)} ₺ (tahmini tutar)";
            }
            catch { /* önemsiz */ }
        }

        cboArac.SelectedIndexChanged += (_, _) => UpdateTutar();
        dtpBas.ValueChanged += (_, _) => UpdateTutar();
        dtpBit.ValueChanged += (_, _) => UpdateTutar();
        UpdateTutar();

        int? createdArac = null;
        decimal createdTutar = 0;
        string createdOdeme = "Nakit";

        btnEkle.Click += (_, _) =>
        {
            if (cboMusteri.SelectedValue == null || cboArac.SelectedValue == null ||
                cboPersonel.SelectedValue == null || cboSube.SelectedValue == null)
            {
                Ui.Warn(dlg, "Lütfen müşteri, araç, personel ve şube alanlarını doldurun.");
                return;
            }
            if (dtpBit.Value.Date <= dtpBas.Value.Date)
            {
                Ui.Warn(dlg, "Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");
                return;
            }
            if (numTutar.Value <= 0)
            {
                Ui.Warn(dlg, "Toplam tutar sıfırdan büyük olmalıdır.");
                return;
            }

            int musteriId = Convert.ToInt32(cboMusteri.SelectedValue);
            int aracId = Convert.ToInt32(cboArac.SelectedValue);
            int personelId = Convert.ToInt32(cboPersonel.SelectedValue);
            int subeId = Convert.ToInt32(cboSube.SelectedValue);
            decimal tutar = numTutar.Value;
            string odeme = cboOdeme.SelectedItem?.ToString() ?? "Nakit";

            try
            {
                Db.Exec("sp_KiralamaEkle",
                    ("@AracID", aracId),
                    ("@MusteriID", musteriId),
                    ("@PersonelID", personelId),
                    ("@AlisSubeID", subeId),
                    ("@TeslimSubeID", subeId),
                    ("@BaslangicTarihi", dtpBas.Value.Date),
                    ("@BitisTarihi", dtpBit.Value.Date),
                    ("@ToplamTutar", tutar),
                    ("@OdemeTipi", odeme));

                createdArac = aracId;
                createdTutar = tutar;
                createdOdeme = odeme;
                Ui.Info(dlg,
                    $"Kiralama başarıyla oluşturuldu.\n\nTarih: {dtpBas.Value:dd.MM.yyyy} → {dtpBit.Value:dd.MM.yyyy}\nTutar: {tutar.ToString("N2", Tr)} ₺\nÖdeme tipi: {odeme}\n\nAraç durumu 'Kirada' olarak güncellendi.",
                    "Kiralama Oluşturuldu");
                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                SetStatus(ShowSqlError(dlg, ex).Replace("\n", " "));
            }
            catch (Exception ex)
            {
                SetStatus("Hata: " + ex.Message);
                Ui.Warn(dlg, ex.Message);
            }
        };

        btnVazgec.Click += (_, _) =>
        {
            dlg.DialogResult = DialogResult.Cancel;
            dlg.Close();
        };

        dlg.Controls.Add(flow);
        dlg.Shown += (_, _) => cboMusteri.Focus();

        if (dlg.ShowDialog(FindForm()) == DialogResult.OK && createdArac != null)
        {
            Run(() =>
            {
                var dt = ReloadGrid();
                return $"Kiralama oluşturuldu · Araç #{createdArac} · {createdTutar.ToString("N2", Tr)} ₺ · {createdOdeme} · {dt.Rows.Count} kayıt";
            });
        }
    }

    // ------------------------------------------------------------------ işlemler
    private void KiralamayiTamamla()
    {
        var id = Ui.SelectedId(_grid, "KiralamaID");
        if (id == null)
        {
            Ui.Warn(this, "Önce listeden bir kiralama kaydı seçin.");
            return;
        }
        if (!Ui.Confirm(this, $"Kiralama #{id} tamamlansın mı?\nTeslim tarihi: {_dtpTeslim.Value:dd.MM.yyyy}\n\ndbo.sp_KiralamaTamamla çağrılacak."))
            return;

        Run(() =>
        {
            var dt = Db.Sp("sp_KiralamaTamamla", ("@KiralamaID", id.Value), ("@TeslimTarihi", _dtpTeslim.Value.Date));
            if (dt.Rows.Count > 0)
            {
                var r = dt.Rows[0];
                Ui.Info(this,
                    $"Kiralama #{id} tamamlandı.\n\nGün sayısı: {r["GunSayisi"]}\nGecikme: {r["GecikmeGunu"]} gün\nToplam tutar: {Convert.ToDecimal(r["ToplamTutar"]).ToString("N2", Tr)} ₺\n\nAraç yeniden 'Müsait' durumuna alındı.",
                    "Kiralama Tamamlandı");
            }
            var g = ReloadGrid();
            return $"Kiralama #{id} tamamlandı · {g.Rows.Count} kayıt";
        });
    }

    private void SureUzat()
    {
        var id = Ui.SelectedId(_grid, "KiralamaID");
        if (id == null)
        {
            Ui.Warn(this, "Önce listeden bir kiralama kaydı seçin.");
            return;
        }
        int ekGun = (int)_numEkGun.Value;

        Run(() =>
        {
            var dt = Db.Sp("sp_KiralamaUzati", ("@KiralamaID", id.Value), ("@EkGun", ekGun));
            if (dt.Rows.Count > 0)
            {
                var r = dt.Rows[0];
                Ui.Info(this,
                    $"Kiralama #{id} süresi uzatıldı.\n\nEski bitiş: {Convert.ToDateTime(r["EskiBitisTarihi"]):dd.MM.yyyy}\nYeni bitiş: {Convert.ToDateTime(r["YeniBitisTarihi"]):dd.MM.yyyy} (+{r["EkGun"]} gün)\nEski tutar: {Convert.ToDecimal(r["EskiTutarTL"]).ToString("N2", Tr)} ₺\nYeni tutar: {Convert.ToDecimal(r["YeniTutarTL"]).ToString("N2", Tr)} ₺",
                    "Süre Uzatıldı");
            }
            var g = ReloadGrid();
            return $"Kiralama #{id} süresi {ekGun} gün uzatıldı · {g.Rows.Count} kayıt";
        });
    }
}
