using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace AracKiralamaUI;

/// <summary>Ortak arayüz yardımcıları: yuvarlatılmış buton/kart, tablo stilleri.</summary>
public static class Ui
{
    // ------------------------------------------------------------------ renk / metin
    public static Color Adjust(Color c, double factor)
    {
        int Ch(int v) => Math.Max(0, Math.Min(255, (int)Math.Round(v * factor)));
        return Color.FromArgb(c.A, Ch(c.R), Ch(c.G), Ch(c.B));
    }

    public static string Norm(string s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s)
        {
            switch (ch)
            {
                case 'ı': case 'İ': case 'I': sb.Append('i'); break;
                case 'Ç': case 'ç': sb.Append('c'); break;
                case 'Ğ': case 'ğ': sb.Append('g'); break;
                case 'Ö': case 'ö': sb.Append('o'); break;
                case 'Ş': case 'ş': sb.Append('s'); break;
                case 'Ü': case 'ü': sb.Append('u'); break;
                case 'Â': case 'â': sb.Append('a'); break;
                case 'Î': case 'î': sb.Append('i'); break;
                case 'Û': case 'û': sb.Append('u'); break;
                default: sb.Append(char.ToLowerInvariant(ch)); break;
            }
        }
        return sb.ToString();
    }

    public static GraphicsPath RoundRect(Rectangle r, int radius)
    {
        var path = new GraphicsPath();
        int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        if (d <= 0) { path.AddRectangle(r); return path; }
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    // ------------------------------------------------------------------ kontroller
    public static UiButton Button(string text, Color color, EventHandler onClick, int height = 34, int minWidth = 0, Color? textColor = null)
        => new(text, color, textColor, onClick, height, minWidth);

    public static UiButton GhostButton(string text, EventHandler onClick, int height = 32)
        => new(text, Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85), onClick, height);

    public static ComboBox Combo(int width = 300)
    {
        return new ComboBox
        {
            Width = width,
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = Theme.Body,
            BackColor = Color.White,
            ForeColor = Theme.Text,
            IntegralHeight = false,
            DropDownHeight = 280,
            Margin = new Padding(0, 0, 0, 8)
        };
    }

    public static TextBox TextBox(int width = 300, string placeholder = null)
    {
        return new TextBox
        {
            Width = width,
            Font = Theme.Body,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            ForeColor = Theme.Text,
            PlaceholderText = placeholder ?? string.Empty,
            Margin = new Padding(0, 0, 0, 8)
        };
    }

    public static NumericUpDown Money(int width = 300)
    {
        return new NumericUpDown
        {
            Width = width,
            Font = Theme.Body,
            DecimalPlaces = 2,
            ThousandsSeparator = true,
            Maximum = 100000000m,
            Minimum = 0m,
            Increment = 100m,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            TextAlign = HorizontalAlignment.Right,
            Margin = new Padding(0, 0, 0, 8)
        };
    }

    public static DateTimePicker Date(int width = 300)
    {
        return new DateTimePicker
        {
            Width = width,
            Format = DateTimePickerFormat.Short,
            Font = Theme.Body,
            Margin = new Padding(0, 0, 0, 8)
        };
    }

    public static Label FieldLabel(string text)
        => new() { Text = text, Font = Theme.SmallBold, ForeColor = Theme.Muted, AutoSize = true, Margin = new Padding(0, 0, 0, 3) };

    /// <summary>FlowLayoutPanel içine "etiket + alan" ikilisi ekler.</summary>
    public static void AddField(FlowLayoutPanel flow, string label, Control input)
    {
        flow.Controls.Add(FieldLabel(label));
        flow.Controls.Add(input);
    }

    /// <summary>Form kartlarında kullanılan dikey akış paneli.</summary>
    public static FlowLayoutPanel FormFlow()
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Theme.Card,
            Padding = new Padding(0, 4, 6, 4)
        };
    }

    // ------------------------------------------------------------------ tablo
    public static DataGridView Grid()
    {
        var g = new DataGridView();
        g.Dock = DockStyle.Fill;
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.AllowUserToOrderColumns = false;
        g.AutoGenerateColumns = true;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.None;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Color.FromArgb(241, 245, 249);
        g.RowHeadersVisible = false;
        g.RowTemplate.Height = 36;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.MultiSelect = false;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersHeight = 40;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Theme.Muted,
            Font = Theme.SmallBold,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(6, 0, 6, 0),
            SelectionBackColor = Color.FromArgb(248, 250, 252),
            SelectionForeColor = Theme.Muted
        };
        g.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Theme.Text,
            Font = Theme.Body,
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = Theme.Text,
            Padding = new Padding(6, 0, 6, 0)
        };
        g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(250, 251, 253)
        };
        g.DataBindingComplete += (_, _) => FormatGrid(g);
        g.CellFormatting += Grid_CellFormatting;
        g.DataError += (_, e) => { e.ThrowException = false; };
        return g;
    }

    private static bool IsMoney(string n)
        => n.Contains("tutar") || n.Contains("ucret") || n.Contains("maliyet") || n.Contains("ciro")
           || n.Contains("kar") || n.EndsWith("tl") || n.Contains("vergi") || n.Contains("maas")
           || n == "enucuz" || n == "enpahali";

    private static bool IsDateOnly(string n)
        => n is "baslangictarihi" or "bitistarihi" or "bakimtarihi" or "eskibitistarihi"
            or "yenibitistarihi" or "teslimtarihi" or "tarih1" or "tarih2";

    private static bool IsCountName(string n)
        => n.EndsWith("id") || n == "kayitno" || n.EndsWith("sayisi") || n.EndsWith("adet")
           || n == "islemadedi" || n == "islemadedi" || n.EndsWith("adedi") || n == "riskoskoru"
           || n == "modelmili" || n == "modelyili" || n == "yil" || n == "ay";

    /// <summary>
    /// Kolon genişlik ağırlıklarını (FillWeight) ayarlar; 0 veya negatif ağırlık kolonu gizler.
    /// Ağırlıklar grid.Tag içinde saklanır ve her veri bağlama sonrasında (FormatGrid'den sonra) yeniden uygulanır.
    /// </summary>
    public static void Weights(DataGridView grid, params (string column, float weight)[] weights)
    {
        if (grid.Tag is not Dictionary<string, float> map)
        {
            map = new Dictionary<string, float>();
            grid.Tag = map;
            grid.DataBindingComplete += (s, _) => ApplyWeights((DataGridView)s);
        }
        foreach (var (name, weight) in weights) map[name] = weight;
        ApplyWeights(grid);
    }

    private static void ApplyWeights(DataGridView grid)
    {
        if (grid.Tag is not Dictionary<string, float> map) return;
        grid.SuspendLayout();
        try
        {
            foreach (var (name, weight) in map)
            {
                if (!grid.Columns.Contains(name)) continue;
                var col = grid.Columns[name];
                if (weight <= 0f)
                {
                    col.Visible = false;
                    continue;
                }
                col.FillWeight = weight;
                col.MinimumWidth = 34;
            }
        }
        finally
        {
            grid.ResumeLayout();
        }
    }

    private static readonly Dictionary<string, string> HeaderMap = new()
    {
        ["KiralamaID"] = "Kiralama No",
        ["RezervasyonID"] = "Rez. No",
        ["OdemeID"] = "No",
        ["BakimID"] = "No",
        ["AracID"] = "Araç No",
        ["MusteriID"] = "No",
        ["MusteriAdSoyad"] = "Müşteri",
        ["AdSoyad"] = "Ad Soyad",
        ["BaslangicTarihi"] = "Başlangıç",
        ["BitisTarihi"] = "Bitiş",
        ["OdemeTipi"] = "Ödeme Tipi",
        ["OdemeTarihi"] = "Ödeme Tarihi",
        ["GunlukUcret"] = "Günlük Ücret",
        ["ToplamTutar"] = "Toplam Tutar",
        ["TahminiTutar"] = "Tahmini Tutar",
        ["BakimTarihi"] = "Tarih",
        ["TamamlandiMi"] = "Tamam",
        ["Aciklama"] = "Açıklama",
        ["Musteri"] = "Müşteri",
        ["AracDurumu"] = "Araç Durumu",
        ["TC_Kimlik"] = "TC Kimlik",
        ["EhliyetNo"] = "Ehliyet No",
        ["AracSayisi"] = "Araç Sayısı",
        ["OranYuzde"] = "Oran %",
        ["CiroOraniYuzde"] = "Ciro Oranı %",
        ["IslemAdedi"] = "İşlem Adedi",
        ["ToplamKiralama"] = "Kiralama",
        ["AktifKiralama"] = "Aktif",
        ["TamamlananCiro"] = "Tamamlanan Ciro",
        ["SubeAdi"] = "Şube",
        ["DolulukBar"] = "Doluluk",
        ["ModelYili"] = "Yıl",
        ["VitesTipi"] = "Vites",
        ["YakitTipi"] = "Yakıt",
        ["RiskSkoru"] = "Risk",
        ["OzetSatir"] = "Özet",
        ["DurumGrubu"] = "Durum",
        ["KiralanmaSayisi"] = "Kiralama",
        ["BakimSayisi"] = "Bakım",
        ["ToplamBakimMaliyeti"] = "Bakım Maliyeti"
    };

    public static void FormatGrid(DataGridView g)
    {
        // Onay kutusu (bit) kolonlarını, renkli "✔ Evet / ✖ Hayır" metnini gösterebilen metin kolonlarına çevir.
        for (int i = 0; i < g.Columns.Count; i++)
        {
            if (g.Columns[i] is not DataGridViewCheckBoxColumn chk || string.IsNullOrEmpty(chk.DataPropertyName)) continue;
            var txt = new DataGridViewTextBoxColumn
            {
                Name = chk.Name,
                DataPropertyName = chk.DataPropertyName,
                HeaderText = chk.HeaderText,
                ValueType = typeof(bool),
                Visible = chk.Visible,
                ReadOnly = true,
                FillWeight = chk.FillWeight,
                MinimumWidth = chk.MinimumWidth
            };
            g.Columns.RemoveAt(i);
            g.Columns.Insert(i, txt);
        }

        foreach (DataGridViewColumn col in g.Columns)
        {
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            var n = Norm(col.Name);
            if (HeaderMap.TryGetValue(col.Name, out var header)) col.HeaderText = header;

            if (IsMoney(n))
            {
                col.DefaultCellStyle.Format = "N2";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.ForeColor = Theme.Text;
                col.FillWeight = 85;
            }
            else if (col.ValueType == typeof(DateTime) || col.ValueType == typeof(DateTime?))
            {
                col.DefaultCellStyle.Format = IsDateOnly(n) ? "dd.MM.yyyy" : "dd.MM.yyyy HH:mm";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                col.FillWeight = 90;
            }
            else if (IsCountName(n))
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.FillWeight = 62;
            }
            else if (n.Contains("durum"))
            {
                col.FillWeight = 82;
            }
            else if (n.Contains("aciklama") || n == "ozetsatir" || n.Contains("adres"))
            {
                col.FillWeight = 190;
            }
            else if (n == "plaka")
            {
                col.FillWeight = 78;
                col.DefaultCellStyle.Font = Theme.F(9.5f, FontStyle.Bold);
            }

            if (col.ValueType == typeof(bool) || col.ValueType == typeof(bool?))
            {
                col.FillWeight = 75;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // Başlığı uzun olan sayısal/ID kolonlarının başlığı kesilmesin
            if (col.HeaderText.Length > 9 && col.FillWeight < 90) col.FillWeight = 90;
        }
    }

    private static void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        var g = (DataGridView)sender;
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= g.Columns.Count) return;
        var col = g.Columns[e.ColumnIndex];
        var n = Norm(col.Name);

        if (e.Value == null || e.Value == DBNull.Value)
        {
            e.Value = "—";
            e.FormattingApplied = true;
            return;
        }

        if (e.Value is bool b)
        {
            e.Value = b ? "✔ Evet" : "✖ Hayır";
            e.CellStyle.ForeColor = b ? Theme.Success : Theme.Muted;
            e.CellStyle.Font = Theme.F(9f, FontStyle.Bold);
            e.FormattingApplied = true;
            return;
        }

        if (n.Contains("durum") && e.Value is string durum)
        {
            var s = Norm(durum);
            Color c;
            if (s.Contains("iptal")) c = Theme.Danger;
            else if (s.Contains("tamamlan") || s.Contains("onayland") || s.Contains("donustu") || s.Contains("musait")) c = Theme.Success;
            else if (s.Contains("bekleme") || s.Contains("bakim")) c = Theme.Warning;
            else if (s.Contains("kirada")) c = Theme.Sky;
            else if (s.Contains("aktif")) c = Theme.Primary;
            else c = Theme.Text;
            e.CellStyle.ForeColor = c;
            e.CellStyle.Font = Theme.F(9f, FontStyle.Bold);
        }
        else if (n == "oncelik" && e.Value is string oncelik)
        {
            var s = Norm(oncelik);
            e.CellStyle.Font = Theme.F(9f, FontStyle.Bold);
            e.CellStyle.ForeColor = s.Contains("kritik") ? Theme.Danger : s.Contains("dikkat") ? Theme.Warning : Theme.Success;
        }
        else if (n.Contains("rozet") && e.Value is string rozet)
        {
            var s = Norm(rozet);
            e.CellStyle.Font = Theme.F(9f, FontStyle.Bold);
            e.CellStyle.ForeColor = s.Contains("servis") ? Theme.Warning : Theme.Success;
        }
    }

    // ------------------------------------------------------------------ veri seçimi
    /// <summary>Grid'de seçili satırdan tamsayı kolon değerini okur.</summary>
    public static int? SelectedId(DataGridView g, string column)
    {
        if (g.CurrentRow == null || !g.Columns.Contains(column)) return null;
        var v = g.CurrentRow.Cells[column].Value;
        if (v == null || v == DBNull.Value) return null;
        return int.TryParse(v.ToString(), out var id) ? id : null;
    }

    public static void Info(IWin32Window owner, string message, string title = "Bilgi")
        => MessageBox.Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Warn(IWin32Window owner, string message, string title = "Uyarı")
        => MessageBox.Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Confirm(IWin32Window owner, string message, string title = "Onay")
        => MessageBox.Show(owner, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}

/// <summary>Yuvarlatılmış köşeli, hover efektli düğme.</summary>
public class UiButton : Button
{
    public Color BaseColor;
    public Color TextColor;
    public int CornerRadius = 9;
    private bool _hover;

    public UiButton(string text, Color baseColor, Color? textColor = null, EventHandler onClick = null, int height = 34, int minWidth = 0)
    {
        Text = text;
        BaseColor = baseColor;
        TextColor = textColor ?? Color.White;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font = Theme.Button;
        Cursor = Cursors.Hand;
        Height = height;
        int measured = TextRenderer.MeasureText(text, Font).Width;
        Width = Math.Max(minWidth, measured + 34);
        TabStop = false;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        MouseEnter += (_, _) => { _hover = true; Invalidate(); };
        MouseLeave += (_, _) => { _hover = false; Invalidate(); };
        if (onClick != null) Click += onClick;
    }

    public void SetColors(Color bg, Color? fg = null)
    {
        BaseColor = bg;
        if (fg.HasValue) TextColor = fg.Value;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = Ui.RoundRect(rect, CornerRadius);
        Color fill = !Enabled ? Color.FromArgb(203, 213, 225) : _hover ? Ui.Adjust(BaseColor, 0.9) : BaseColor;
        using (var b = new SolidBrush(fill)) g.FillPath(b, path);
        TextRenderer.DrawText(g, Text, Font, rect, Enabled ? TextColor : Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

/// <summary>Yuvarlatılmış köşeli beyaz kart.</summary>
public class Card : Panel
{
    public int Radius = 12;

    public Card()
    {
        DoubleBuffered = true;
        BackColor = Theme.Card;
        Padding = new Padding(14);
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = Ui.RoundRect(rect, Radius);
        using var brush = new SolidBrush(BackColor);
        g.FillPath(brush, path);
        using var pen = new Pen(Theme.Border);
        g.DrawPath(pen, path);
    }
}
