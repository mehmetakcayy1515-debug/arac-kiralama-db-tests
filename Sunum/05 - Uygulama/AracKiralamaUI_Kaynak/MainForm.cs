using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using AracKiralamaUI.Pages;

namespace AracKiralamaUI;

public class MainForm : Form
{
    private readonly Panel _contentHost;
    private readonly Label _lblCrumb;
    private readonly Label _lblStatus;
    private readonly Label _lblConnState;
    private readonly Label _lblConnInfo;
    private readonly Dictionary<string, PageBase> _pages = new();
    private readonly Dictionary<string, Button> _navButtons = new();
    private readonly Dictionary<string, string> _titles = new();
    private Button _activeNav;

    public MainForm()
    {
        Text = "Araç Kiralama Yönetim Sistemi — AracKiralama14DB";
        AutoScaleDimensions = new SizeF(96f, 96f);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1400, 860);
        MinimumSize = new Size(1024, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Bg;
        Font = Theme.Body;
        DoubleBuffered = true;

        // ---------------- kenar çubuğu
        var sidebar = new Panel { Dock = DockStyle.Left, Width = 238, BackColor = Theme.Sidebar };

        var brand = new Panel { Dock = DockStyle.Top, Height = 94, BackColor = Theme.Sidebar };
        brand.Controls.Add(new Label
        {
            Text = "🚗",
            Font = new Font("Segoe UI Emoji", 19f),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(18, 26)
        });
        brand.Controls.Add(new Label
        {
            Text = "Araç Kiralama",
            Font = Theme.F(14f, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(64, 27)
        });
        brand.Controls.Add(new Label
        {
            Text = "YÖNETİM SİSTEMİ",
            Font = Theme.F(7.75f, FontStyle.Bold),
            ForeColor = Color.FromArgb(148, 163, 184),
            AutoSize = true,
            Location = new Point(66, 53)
        });

        var nav = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Theme.Sidebar,
            Padding = new Padding(14, 10, 14, 10)
        };

        var connPanel = new Panel { Dock = DockStyle.Bottom, Height = 74, BackColor = Theme.Sidebar };
        connPanel.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(30, 41, 59));
            e.Graphics.DrawLine(pen, 16, 0, connPanel.Width - 16, 0);
        };
        _lblConnState = new Label
        {
            Text = "●  Bağlanıyor...",
            Font = Theme.F(8.75f, FontStyle.Bold),
            ForeColor = Color.FromArgb(148, 163, 184),
            AutoSize = true,
            Location = new Point(20, 16)
        };
        _lblConnInfo = new Label
        {
            Text = "AracKiralama14DB",
            Font = Theme.F(8f),
            ForeColor = Color.FromArgb(148, 163, 184),
            AutoSize = false,
            AutoEllipsis = true,
            Width = 200,
            Height = 20,
            Location = new Point(20, 40)
        };
        connPanel.Controls.Add(_lblConnState);
        connPanel.Controls.Add(_lblConnInfo);

        sidebar.Controls.Add(nav);
        sidebar.Controls.Add(connPanel);
        sidebar.Controls.Add(brand);

        // ---------------- üst çubuk
        var topbar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
        var topLine = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Theme.Border };
        _lblCrumb = new Label
        {
            Text = "AracKiralama14DB",
            Font = Theme.F(9.75f, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Location = new Point(24, 18)
        };
        var refreshWrap = new Panel { Dock = DockStyle.Right, Width = 116, BackColor = Color.White, Padding = new Padding(0, 11, 16, 11) };
        var btnRefresh = Ui.GhostButton("⟳  Yenile", (_, _) => RefreshCurrent());
        btnRefresh.Dock = DockStyle.Fill;
        refreshWrap.Controls.Add(btnRefresh);
        topbar.Controls.Add(_lblCrumb);
        topbar.Controls.Add(refreshWrap);
        topbar.Controls.Add(topLine);

        // ---------------- durum çubuğu
        var statusbar = new Panel { Dock = DockStyle.Bottom, Height = 30, BackColor = Color.White };
        var statusLine = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Theme.Border };
        _lblStatus = new Label
        {
            Text = "Hazır",
            Dock = DockStyle.Fill,
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(18, 0, 0, 0),
            AutoEllipsis = true
        };
        statusbar.Controls.Add(_lblStatus);
        statusbar.Controls.Add(statusLine);

        // ---------------- içerik alanı
        _contentHost = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Bg };

        Controls.Add(_contentHost);
        Controls.Add(statusbar);
        Controls.Add(topbar);
        Controls.Add(sidebar);

        // ---------------- sayfalar
        var defs = new (string key, string navText, Func<PageBase> factory)[]
        {
            ("dashboard", "📊   Genel Bakış", () => new DashboardPage(SetStatus)),
            ("araclar", "🚗   Araçlar", () => new AraclarPage(SetStatus)),
            ("kiralamalar", "📄   Kiralamalar", () => new KiralamalarPage(SetStatus)),
            ("rezervasyonlar", "📅   Rezervasyonlar", () => new RezervasyonlarPage(SetStatus)),
            ("musteriler", "👥   Müşteriler", () => new MusterilerPage(SetStatus)),
            ("odemeler", "💳   Ödemeler", () => new OdemelerPage(SetStatus)),
            ("bakim", "🔧   Bakım", () => new BakimPage(SetStatus)),
            ("raporlar", "📈   Raporlar", () => new RaporlarPage(SetStatus)),
            ("test", "🧪   Çakışma Testi", () => new CakismaTestiPage(SetStatus))
        };

        foreach (var (key, navText, factory) in defs)
        {
            var page = factory();
            page.Visible = false;
            _pages[key] = page;
            _titles[key] = page.Title;
            _contentHost.Controls.Add(page);

            var btn = new Button
            {
                Text = navText,
                Width = 210,
                Height = 42,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Sidebar,
                ForeColor = Theme.SidebarText,
                Font = Theme.F(10f),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 6),
                TabStop = false,
                Tag = key
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btn.FlatAppearance.MouseDownBackColor = Theme.SidebarHover;
            btn.Click += (_, _) => Navigate(key);
            _navButtons[key] = btn;
            nav.Controls.Add(btn);
        }

        // ---------------- bağlantı kontrolü
        var (ok, info) = Db.TestConnection();
        if (ok)
        {
            _lblConnState.Text = "●  Bağlı";
            _lblConnState.ForeColor = Color.FromArgb(74, 222, 128);
            _lblConnInfo.Text = info;
        }
        else
        {
            _lblConnState.Text = "●  Bağlantı yok";
            _lblConnState.ForeColor = Color.FromArgb(248, 113, 113);
            _lblConnInfo.Text = "localhost · AracKiralama14DB";
        }

        Shown += (_, _) => Navigate("dashboard");
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // DPI ölçeklemesi sonrası pencere ekranın dışına taşmasın
        var wa = Screen.FromControl(this).WorkingArea;
        if (Width > wa.Width - 16) Width = wa.Width - 16;
        if (Height > wa.Height - 16) Height = wa.Height - 16;
        Location = new Point(wa.X + Math.Max(0, (wa.Width - Width) / 2), wa.Y + Math.Max(0, (wa.Height - Height) / 2));
    }

    private void SetStatus(string text) => _lblStatus.Text = text;

    private void RefreshCurrent()
    {
        var current = _pages.Values.FirstOrDefault(p => p.Visible);
        current?.RefreshData();
    }

    private void Navigate(string key)
    {
        if (!_pages.TryGetValue(key, out var page)) return;

        foreach (var p in _pages.Values) p.Visible = false;
        page.Visible = true;
        page.BringToFront();

        foreach (var (k, b) in _navButtons)
        {
            bool active = k == key;
            b.BackColor = active ? Theme.Primary : Theme.Sidebar;
            b.ForeColor = active ? Color.White : Theme.SidebarText;
            b.Font = Theme.F(10f, active ? FontStyle.Bold : FontStyle.Regular);
            b.FlatAppearance.MouseOverBackColor = active ? Theme.Primary : Theme.SidebarHover;
            b.FlatAppearance.MouseDownBackColor = active ? Theme.Primary : Theme.SidebarHover;
        }
        _activeNav = _navButtons[key];
        _lblCrumb.Text = $"AracKiralama14DB   /   {_titles[key]}";
        SetStatus($"{_titles[key]} yükleniyor...");
        page.RefreshData();
    }
}
