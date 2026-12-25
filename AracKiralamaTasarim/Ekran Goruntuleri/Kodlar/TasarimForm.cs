using System.ComponentModel;
using System.Drawing.Imaging;

namespace AracKiralamaTasarim;

/// <summary>
/// Görsel tasarımı önizleyen pencere. "PNG Kaydet" butonu tasarımı 3840×2160
/// çözünürlükte kaydeder; "Veritabanından Yenile" canlı AracKiralama14DB verisini
/// yeniden okur.
/// </summary>
[DesignerCategory("Code")]
internal sealed class TasarimForm : Form
{
    private readonly PictureBox _preview = new();
    private readonly Label _status = new();
    private readonly Label _title = new();
    private readonly Button _btnSave = new();
    private readonly Button _btnLive = new();
    private readonly Button _btnReload = new();
    private PosterData _data;

    public TasarimForm()
    {
        Text = "Görsel Tasarım — AracKiralama14DB (C# WinForms / GDI+)";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1340, 880);
        MinimumSize = new Size(980, 660);
        BackColor = Color.FromArgb(11, 18, 32);
        ForeColor = Color.FromArgb(226, 232, 240);
        Font = new Font("Segoe UI", 9.5f);
        AutoScaleMode = AutoScaleMode.None;
        KeyPreview = true;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = Color.FromArgb(11, 18, 32)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58f));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));

        // ---- Üst çubuk ----
        var top = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(15, 23, 42), Margin = Padding.Empty };

        _title.AutoSize = true;
        _title.Text = "Görsel Tasarım — C# WinForms (GDI+) ile çizildi";
        _title.ForeColor = Color.FromArgb(226, 232, 240);
        _title.Font = new Font("Segoe UI Semibold", 10.5f);
        _title.Location = new Point(16, 19);

        _btnSave.Text = "PNG Kaydet (3840×2160)";
        StyleButton(_btnSave, Color.FromArgb(59, 130, 246), 192);
        _btnSave.Click += (_, _) => SavePng();

        _btnLive.Text = "Canlı Uygulamayı Aç";
        StyleButton(_btnLive, Color.FromArgb(16, 185, 129), 170);
        _btnLive.Click += (_, _) =>
        {
            var live = new AracKiralamaUI.MainForm();
            live.FormClosed += (_, _) => Close();
            live.Show();
            Hide();
        };

        _btnReload.Text = "Veritabanından Yenile";
        StyleButton(_btnReload, Color.FromArgb(30, 41, 59), 170);
        _btnReload.Click += (_, _) => ReloadData();

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 12, 12, 0)
        };
        buttons.Controls.Add(_btnSave);
        buttons.Controls.Add(_btnLive);
        buttons.Controls.Add(_btnReload);

        top.Controls.Add(_title);
        top.Controls.Add(buttons);
        root.Controls.Add(top, 0, 0);

        // ---- Önizleme ----
        var host = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(11, 18, 32),
            Padding = new Padding(14),
            Margin = Padding.Empty
        };
        _preview.Dock = DockStyle.Fill;
        _preview.BackColor = Color.FromArgb(11, 18, 32);
        _preview.SizeMode = PictureBoxSizeMode.Zoom;
        _preview.TabStop = false;
        host.Controls.Add(_preview);
        root.Controls.Add(host, 0, 1);

        // ---- Durum çubuğu ----
        _status.Dock = DockStyle.Fill;
        _status.TextAlign = ContentAlignment.MiddleLeft;
        _status.BackColor = Color.FromArgb(11, 18, 32);
        _status.ForeColor = Color.FromArgb(125, 211, 252);
        _status.Font = new Font("Segoe UI", 9f);
        _status.Padding = new Padding(16, 0, 0, 4);
        _status.Margin = Padding.Empty;
        root.Controls.Add(_status, 0, 2);

        Controls.Add(root);

        KeyDown += (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.S) SavePng();
        };
        Shown += (_, _) => ReloadData();
    }

    private static void StyleButton(Button b, Color back, int width)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.BackColor = back;
        b.ForeColor = Color.White;
        b.FlatAppearance.BorderSize = 0;
        b.Font = new Font("Segoe UI Semibold", 9.5f);
        b.Size = new Size(width, 32);
        b.Margin = new Padding(8, 0, 0, 0);
        b.Cursor = Cursors.Hand;
        b.TabStop = false;
    }

    private void ReloadData()
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            _data = PosterData.Load();
            var old = _preview.Image;
            _preview.Image = PosterRenderer.Render(_data, 1f); // 1920×1080 önizleme
            old?.Dispose();
            _status.Text = _data.CanliVeri
                ? "Kaynak: canlı AracKiralama14DB veritabanı  ·  Önizleme 1920×1080  ·  Kaydet: 3840×2160 PNG  ·  Kısayol: Ctrl+S"
                : "Kaynak: gömülü anlık görüntü (veritabanına ulaşılamadı)  ·  Önizleme 1920×1080  ·  Kaydet: 3840×2160 PNG";
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void SavePng()
    {
        if (_data == null) ReloadData();
        using var dlg = new SaveFileDialog
        {
            Title = "Görsel Tasarımı PNG Olarak Kaydet",
            Filter = "PNG görüntüsü (*.png)|*.png",
            FileName = "arayuz-tasarimi.png",
            OverwritePrompt = true
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        Cursor = Cursors.WaitCursor;
        try
        {
            using var bmp = PosterRenderer.Render(_data, 2f); // 3840×2160
            bmp.Save(dlg.FileName, ImageFormat.Png);
            _status.Text = $"Kaydedildi: {dlg.FileName}  (3840×2160)";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "PNG kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _preview.Image?.Dispose();
        base.OnFormClosed(e);
    }
}
