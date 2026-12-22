using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace AracKiralamaUI;

/// <summary>Tüm sayfaların ortak iskeleti: başlık + içerik alanı + hata yönetimi.</summary>
public abstract class PageBase : UserControl
{
    protected readonly Action<string> SetStatus;
    protected readonly Panel Body;

    public abstract string Key { get; }
    public abstract string Title { get; }

    protected PageBase(Action<string> setStatus, string title, string subtitle)
    {
        SetStatus = setStatus;
        Dock = DockStyle.Fill;
        BackColor = Theme.Bg;
        Margin = Padding.Empty;
        Padding = Padding.Empty;

        var header = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = Theme.Bg };
        header.Controls.Add(new Label
        {
            Text = title,
            Font = Theme.H1,
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(24, 16)
        });
        header.Controls.Add(new Label
        {
            Text = subtitle,
            Font = Theme.F(9.25f),
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(26, 50)
        });

        Body = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Bg,
            Padding = new Padding(24, 2, 24, 18)
        };

        Controls.Add(Body);
        Controls.Add(header);
    }

    /// <summary>Sayfa görüntülendiğinde verileri tazeler.</summary>
    public virtual void RefreshData() { }

    /// <summary>İşlemi çalıştırır; hata olursa kullanıcıya gösterir ve durum çubuğuna yazar.</summary>
    protected bool Run(Func<string> action, IWin32Window owner = null)
    {
        try
        {
            var status = action();
            if (!string.IsNullOrEmpty(status)) SetStatus(status);
            return true;
        }
        catch (SqlException ex)
        {
            var text = ShowSqlError(owner ?? this, ex);
            SetStatus(text.Replace("\n", " "));
            return false;
        }
        catch (Exception ex)
        {
            SetStatus("Hata: " + ex.Message);
            Ui.Warn(owner ?? this, ex.Message);
            return false;
        }
    }

    protected static string ShowSqlError(IWin32Window owner, SqlException ex)
    {
        string title = ex.Number switch
        {
            50001 or 50020 or 50040 => "Tarih Hatası",
            50002 or 50022 or 50023 or 50043 or 50044 => "Çakışma Engellendi",
            50042 or 50061 => "Kural İhlali",
            50030 or 50031 or 50032 or 50046 => "İşlem Kuralı",
            50004 or 50005 or 50021 or 50041 or 50045 or 50060 or 50062 or 50063 => "Kural İhlali",
            547 => "Kısıt İhlali (Veritabanı Kuralı)",
            2627 or 2601 => "Tekrarlanan Kayıt",
            _ => "SQL Hatası"
        };
        var text = ex.Message;
        MessageBox.Show(owner, $"{text}\n\nSQL Hata Kodu: {ex.Number}", title, MessageBoxButtons.OK,
            ex.Number >= 50000 ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
        return $"SQL {ex.Number}: {text}";
    }
}

/// <summary>Sayfa düzenlerinde tekrar eden kart/panel üretimi.</summary>
public static class PageLayout
{
    /// <summary>Başlıklı ve tablolu kart.</summary>
    public static Card GridCard(string title, DataGridView grid)
    {
        var card = new Card { Padding = new Padding(14, 10, 14, 14), Dock = DockStyle.Fill };
        var lbl = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 34,
            Font = Theme.H3,
            ForeColor = Theme.Text,
            TextAlign = ContentAlignment.MiddleLeft
        };
        grid.Dock = DockStyle.Fill;
        card.Controls.Add(grid);
        card.Controls.Add(lbl);
        return card;
    }

    /// <summary>Sağ tarafta sabit genişlikte form kartı oluşturur.</summary>
    public static Panel RightForm(string title, string subtitle, out FlowLayoutPanel flow, int width = 380)
    {
        flow = Ui.FormFlow();
        var header = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Theme.Card };
        header.Controls.Add(new Label
        {
            Text = title,
            Font = Theme.F(12f, FontStyle.Bold),
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(0, 2)
        });
        header.Controls.Add(new Label
        {
            Text = subtitle,
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(0, 29)
        });
        var card = new Card { Dock = DockStyle.Fill, Padding = new Padding(18, 14, 14, 14) };
        card.Controls.Add(flow);
        card.Controls.Add(header);

        var wrap = new Panel
        {
            Dock = DockStyle.Right,
            Width = width,
            BackColor = Theme.Bg,
            Padding = new Padding(14, 0, 0, 0)
        };
        wrap.Controls.Add(card);
        return wrap;
    }

    /// <summary>Combobox'ı (id, görünen metin) tablosuna bağlar.</summary>
    public static void BindCombo(ComboBox combo, object dataSource, string valueMember, string displayMember)
    {
        combo.DataSource = null;
        combo.DisplayMember = displayMember;
        combo.ValueMember = valueMember;
        combo.DataSource = dataSource;
        combo.SelectedIndex = combo.Items.Count > 0 ? 0 : -1;
    }
}
