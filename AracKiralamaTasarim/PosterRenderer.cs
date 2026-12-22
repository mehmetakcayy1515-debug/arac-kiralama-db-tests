using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;

namespace AracKiralamaTasarim;

/// <summary>
/// Görsel tasarımı (1920×1080 mantıksal tuval) tamamen C# / GDI+ ile çizer:
/// koyu gradyan poster, gerçek verilerle Araçlar sayfası penceresi ve sağdaki
/// "YENİ — Veritabanı Tutarlılığı" paneli. 2x ölçekle 3840×2160 PNG üretir.
/// </summary>
internal static class PosterRenderer
{
    public const int W = 1920;
    public const int H = 1080;

    private const float SlideX = 64f;
    private const float SlideRight = 1856f;
    private const float ContentTop = 160f;
    private const float ContentBottom = 1032f;
    private const float PanelW = 432f;
    private const float Gap = 24f;

    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>Tuvali çizer ve bitmap döndürür. Ölçek 2 → 3840×2160.</summary>
    public static Bitmap Render(PosterData data, float scale = 1f)
    {
        int w = (int)Math.Round(W * scale);
        int h = (int)Math.Round(H * scale);
        var bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
        bmp.SetResolution(96f * scale, 96f * scale);

        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.ScaleTransform(scale, scale);

            DrawBackground(g);
            DrawHeader(g, data);
            DrawWindow(g, data);
            DrawPanel(g, data);
            DrawFooter(g, data);

            g.ResetTransform();
        }
        return bmp;
    }

    // ================================================================== Arka plan

    private static void DrawBackground(Graphics g)
    {
        var full = new RectangleF(0, 0, W, H);

        // Taban gradyanı (CSS 140deg: #0b1220 → #101a2e %48 → #17233a)
        using (var lg = Draw.MakeGradient(full, 50f,
                   (0f, Draw.C(0x0B1220)), (0.48f, Draw.C(0x101A2E)), (1f, Draw.C(0x17233A))))
        {
            g.FillRectangle(lg, full);
        }

        // Geniş renk ışıkları
        Draw.RadialGlow(g, 1689.6f, -108f, 540f, 312f, Draw.C(0x3B82F6, 71));
        Draw.RadialGlow(g, -96f, 1188f, 456f, 312f, Draw.C(0x14B8A6, 56));

        // 64px ızgara — merkezde belirgin, kenarlara doğru silikleşir
        using (var pen = new Pen(Color.FromArgb(9, 255, 255, 255), 1f))
        {
            for (int x = 0; x <= W; x += 64) MaskedLine(g, pen, x, 0, x, H);
            for (int y = 0; y <= H; y += 64) MaskedLine(g, pen, 0, y, W, y);
        }

        // Yumuşak mor / turkuaz ışık lekeleri
        Draw.RadialGlow(g, 720f, 70f, 169f, 169f, Draw.C(0xD946EF, 46));
        Draw.RadialGlow(g, 1630f, 1020f, 149.5f, 149.5f, Draw.C(0x14B8A6, 51));
    }

    private static void MaskedLine(Graphics g, Pen pen, float x1, float y1, float x2, float y2)
    {
        const int seg = 24;
        bool horiz = Math.Abs(y2 - y1) < 0.01f;
        float len = horiz ? Math.Abs(x2 - x1) : Math.Abs(y2 - y1);
        int n = Math.Max(1, (int)Math.Ceiling(len / seg));
        for (int i = 0; i < n; i++)
        {
            float t0 = i / (float)n, t1 = (i + 1) / (float)n;
            float ax = x1 + (x2 - x1) * t0, ay = y1 + (y2 - y1) * t0;
            float bx = x1 + (x2 - x1) * t1, by = y1 + (y2 - y1) * t1;
            float mx = (ax + bx) / 2f, my = (ay + by) / 2f;
            // CSS mask: radial-gradient(ellipse at 50% 40%, #000 %30, transparent %80)
            float dx = (mx - 960f) / 1150f, dy = (my - 432f) / 700f;
            float d = (float)Math.Sqrt(dx * dx + dy * dy);
            float m = Math.Clamp((0.80f - d) / 0.50f, 0f, 1f);
            int a = (int)Math.Round(255 * 0.035f * m);
            if (a <= 0) continue;
            pen.Color = Color.FromArgb(a, 255, 255, 255);
            g.DrawLine(pen, ax, ay, bx + (horiz ? 0.4f : 0f), by + (horiz ? 0f : 0.4f));
        }
    }

    // ================================================================== Üst başlık

    private static void DrawHeader(Graphics g, PosterData d)
    {
        float left = SlideX, right = SlideRight, top = 30f;

        // --- Rozet: SQL SERVER • C# WINFORMS • TUTARLI VERİ ---
        var badgeFont = Draw.F(13f, FontStyle.Bold);
        const string badgeText = "SQL SERVER  •  C# WINFORMS  •  TUTARLI VERİ";
        const float badgeLs = 2.2f;
        float badgeTw = Draw.SpacedWidth(g, badgeText, badgeFont, badgeLs);
        const float badgeH = 31f;
        float badgeW = 14f + 8f + 10f + badgeTw + 14f;
        Draw.FillRound(g, left, top, badgeW, badgeH, badgeH / 2f, Draw.C(0x14B8A6, 31));
        Draw.StrokeRound(g, left + 0.5f, top + 0.5f, badgeW - 1f, badgeH - 1f, (badgeH - 1f) / 2f, Draw.C(0x2DD4BF, 89), 1f);
        float bcy = top + badgeH / 2f;
        Draw.RadialGlow(g, left + 14f + 4f, bcy, 11f, 11f, Draw.C(0x2DD4BF, 130));
        using (var b = new SolidBrush(Draw.C(0x2DD4BF))) g.FillEllipse(b, left + 14f, bcy - 4f, 8f, 8f);
        float btH = badgeFont.GetHeight(g);
        Draw.SpacedText(g, badgeText, badgeFont, Draw.C(0x5EEAD4), left + 14f + 8f + 10f, bcy - btH / 2f, badgeLs);

        // --- Başlık: Araç Kiralama Yönetim Sistemi ---
        float h1CssTop = top + badgeH + 10f;
        const float h1Px = 42f;
        var h1 = Draw.F(h1Px, FontStyle.Bold);
        float h1Y = h1CssTop - (h1Px * 1.33f - h1Px * 1.06f) / 2f;
        const string t1 = "Araç Kiralama ";
        const string t2 = "Yönetim Sistemi";
        float w1 = Draw.TextWidth(g, t1, h1);
        Draw.Text(g, t1, h1, Color.White, left - 1.5f, h1Y);
        float w2 = Draw.TextWidth(g, t2, h1) + 8f;
        using (var grad = new LinearGradientBrush(new RectangleF(left + w1 - 1.5f, h1Y, w2, h1Px * 1.4f),
                   Draw.C(0x60A5FA), Draw.C(0x2DD4BF), 0f))
        {
            Draw.Text(g, t2, h1, grad, left + w1 - 1.5f, h1Y);
        }

        // --- Alt başlık ---
        float subY = h1CssTop + h1Px * 1.06f + 6f;
        var subFont = Draw.F(17f);
        var subBold = Draw.F(17f, FontStyle.Bold);
        var spans = new[]
        {
            new Span("Güncel Arayüz", subBold, Draw.C(0xDBE6F5)),
            new Span("  —  AracKiralama14DB veritabanı üzerinde çalışan masaüstü uygulaması  ·  ", subFont, Draw.C(0x9FB0C9)),
            new Span("SQL düzeltmeleri sonrası", subBold, Draw.C(0x6EE7B7))
        };
        Draw.RichText(g, spans, left, subY + 1f, 1400f, 23f);

        // --- Sağdaki amblem ---
        const float markSize = 70f;
        float markX = right - markSize, markY = top + 4f;
        Draw.SoftShadow(g, markX, markY, markSize, markSize, 19f, 14f, 30f, 0.5f, Draw.C(0x0EA5E9));
        Draw.FillRoundGradient(g, markX, markY, markSize, markSize, 19f, 55f,
            (0f, Draw.C(0x1D4ED8)), (0.55f, Draw.C(0x0EA5E9)), (1f, Draw.C(0x14B8A6)));
        var ms = g.Save();
        using (var mc = Draw.RoundRect(markX, markY, markSize, markSize, 19f)) g.SetClip(mc, CombineMode.Intersect);
        using (var hl = new LinearGradientBrush(new RectangleF(markX, markY, markSize, 26f),
                   Color.FromArgb(80, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90f))
        {
            g.FillRectangle(hl, markX, markY, markSize, 26f);
        }
        g.Restore(ms);
        Draw.Car(g, markX + 15f, markY + 15f, 40f, Color.White, 1.7f);

        // Amblem yazısı (sağa hizalı)
        var n1Font = Draw.F(13f, FontStyle.Bold);
        var n2Font = Draw.F(12.5f);
        float noteRight = markX - 14f;
        float noteCy = markY + markSize / 2f;
        float n1H = n1Font.GetHeight(g), n2H = n2Font.GetHeight(g);
        float ny = noteCy - (n1H + 3f + n2H) / 2f;
        const float n1Ls = 1.4f;
        float n1W = Draw.SpacedWidth(g, "CANLI VERİ", n1Font, n1Ls);
        Draw.SpacedText(g, "CANLI VERİ", n1Font, Draw.C(0x7DD3FC), noteRight - n1W, ny, n1Ls);
        Draw.TextRight(g, d.AracOzet, n2Font, Draw.C(0x93A5BF), noteRight, ny + n1H + 3f);
    }

    // ================================================================== Uygulama penceresi

    private static void DrawWindow(Graphics g, PosterData d)
    {
        float wx = SlideX, wy = ContentTop;
        float ww = SlideRight - SlideX - Gap - PanelW; // 1336
        float wh = ContentBottom - ContentTop;         // 872
        var wRect = new RectangleF(wx, wy, ww, wh);

        // Gölge ve dış halkalar
        Draw.SoftShadow(g, wx, wy, ww, wh, 14f, 30f, 70f, 0.62f);
        Draw.StrokeRound(g, wx - 3.5f, wy - 3.5f, ww + 7f, wh + 7f, 17.5f, Color.FromArgb(8, 255, 255, 255), 7f);
        Draw.StrokeRound(g, wx - 0.5f, wy - 0.5f, ww + 1f, wh + 1f, 14f, Color.FromArgb(26, 255, 255, 255), 1f);

        var state = g.Save();
        using (var clip = Draw.RoundRect(wx, wy, ww, wh, 14f)) g.SetClip(clip, CombineMode.Intersect);

        // Pencere zemini
        using (var b = new SolidBrush(Draw.C(0xF5F7FA))) g.FillRectangle(b, wRect);

        // --- Başlık çubuğu ---
        const float tbH = 38f;
        using (var b = new SolidBrush(Draw.C(0x0B1322))) g.FillRectangle(b, wx, wy, ww, tbH);
        using (var pen = new Pen(Color.FromArgb(18, 255, 255, 255), 1f))
            g.DrawLine(pen, wx, wy + tbH - 0.5f, wx + ww, wy + tbH - 0.5f);
        using (var b = new SolidBrush(Draw.C(0xF87171))) g.FillEllipse(b, wx + 16f, wy + tbH / 2f - 5.5f, 11f, 11f);
        using (var b = new SolidBrush(Draw.C(0xFBBF24))) g.FillEllipse(b, wx + 16f + 19f, wy + tbH / 2f - 5.5f, 11f, 11f);
        using (var b = new SolidBrush(Draw.C(0x34D399))) g.FillEllipse(b, wx + 16f + 38f, wy + tbH / 2f - 5.5f, 11f, 11f);
        Draw.TextInRect(g, "Araç Kiralama Yönetim Sistemi — AracKiralama14DB", Draw.SemiF(13f),
            Draw.C(0xCBD5E1), new RectangleF(wx, wy, ww, tbH));

        float appTop = wy + tbH;
        float appH = wh - tbH;
        const float sbW = 186f;

        // --- Kenar çubuğu ---
        using (var b = new SolidBrush(Draw.C(0x0F172A))) g.FillRectangle(b, wx, appTop, sbW, appH);
        DrawSidebar(g, wx, appTop, sbW, appH);

        // --- Ana içerik ---
        DrawMain(g, d, wx + sbW, appTop, ww - sbW, wy + wh);

        g.Restore(state);
    }

    private static void DrawSidebar(Graphics g, float sx, float sy, float sw, float sh)
    {
        // Marka
        float bx = sx + 18f, by = sy + 18f;
        Draw.FillRoundGradient(g, bx, by, 32f, 32f, 9f, 55f, (0f, Draw.C(0x2563EB)), (1f, Draw.C(0x0EA5E9)));
        Draw.Car(g, bx + 6.5f, by + 6.5f, 19f, Color.White, 2.0f);
        Draw.TextInRect(g, "Araç Kiralama", Draw.F(14f, FontStyle.Bold), Color.White,
            new RectangleF(bx + 41f, by, 120f, 18f), StringAlignment.Near, StringAlignment.Center);
        Draw.SpacedText(g, "YÖNETİM SİSTEMİ", Draw.F(8.5f, FontStyle.Bold), Draw.C(0x7C8BA1),
            bx + 41f, by + 20.5f, 1.1f);

        // Menü öğeleri
        string[] items =
        {
            "Genel Bakış", "Araçlar", "Kiralamalar", "Rezervasyonlar", "Müşteriler",
            "Ödemeler", "Bakım", "Raporlar", "Çakışma Testi"
        };
        float itemX = sx + 12f, itemW = sw - 24f, itemH = 33f, gap = 3f;
        float navY = by + 32f + 16f;
        var navFont = Draw.SemiF(12.5f);
        var tagFont = Draw.F(8f, FontStyle.Bold);
        const float tagLs = 0.4f;
        float tagTw = Draw.SpacedWidth(g, "YENİ", tagFont, tagLs);

        for (int i = 0; i < items.Length; i++)
        {
            float iy = navY + i * (itemH + gap);
            bool active = i == 1;
            Color fg = active ? Color.White : Draw.C(0x94A3B8);

            if (active)
            {
                Draw.SoftShadow(g, itemX, iy, itemW, itemH, 7f, 6f, 14f, 0.36f, Draw.C(0x2563EB));
                Draw.FillRoundGradient(g, itemX, iy, itemW, itemH, 7f, 0f, (0f, Draw.C(0x2563EB)), (1f, Draw.C(0x3B82F6)));
            }

            DrawNavIcon(g, i, itemX + 9f, iy + (itemH - 14f) / 2f, 14f, fg);
            Draw.TextInRect(g, items[i], navFont, fg,
                new RectangleF(itemX + 9f + 14f + 8f, iy, itemW - 40f, itemH), StringAlignment.Near, StringAlignment.Center);

            // "Çakışma Testi" öğesinin sağındaki YENİ etiketi
            if (i == items.Length - 1)
            {
                float tagW = 8f + tagTw, tagH = 15f;
                float tx = itemX + itemW - 9f - tagW, ty = iy + (itemH - tagH) / 2f;
                Draw.FillRound(g, tx, ty, tagW, tagH, 4f, Draw.C(0xF472B6, 46));
                Draw.StrokeRound(g, tx + 0.5f, ty + 0.5f, tagW - 1f, tagH - 1f, 3.5f, Draw.C(0xF472B6, 102), 1f);
                float tagH2 = tagFont.GetHeight(g);
                Draw.SpacedText(g, "YENİ", tagFont, Draw.C(0xF9A8D4), tx + 4f, ty + (tagH - tagH2) / 2f, tagLs);
            }
        }

        // Alt bilgi: bağlantı durumu
        float footX = sx + 18f;
        float footBottom = sy + sh - 14f;
        var dbFont = Draw.F(10.5f);
        var stFont = Draw.F(11.5f, FontStyle.Bold);
        float dbH = dbFont.GetHeight(g), stH = stFont.GetHeight(g);
        float dbY = footBottom - dbH;
        float stY = dbY - 15f - stH;
        float lineY = stY - 10f - 0.5f;
        using (var pen = new Pen(Color.FromArgb(18, 255, 255, 255), 1f))
            g.DrawLine(pen, footX, lineY, sx + sw - 18f, lineY);

        float dotCy = stY + stH / 2f;
        Draw.RadialGlow(g, footX + 3.5f, dotCy, 8f, 8f, Draw.C(0x34D399, 110));
        using (var b = new SolidBrush(Draw.C(0x34D399))) g.FillEllipse(b, footX, dotCy - 3.5f, 7f, 7f);
        Draw.TextInRect(g, "Bağlı", stFont, Draw.C(0x34D399), new RectangleF(footX + 13f, stY - 2f, 80f, stH + 4f), StringAlignment.Near, StringAlignment.Center);
        Draw.Text(g, "MSI · AracKiralama14DB", dbFont, Draw.C(0x64748B), footX, dbY);
    }

    private static void DrawNavIcon(Graphics g, int index, float x, float y, float size, Color color)
    {
        const float sw = 1.8f;
        switch (index)
        {
            case 0: Draw.Dashboard(g, x, y, size, color, sw); break;
            case 1: Draw.Car(g, x, y, size, color, sw); break;
            case 2: Draw.Document(g, x, y, size, color, sw); break;
            case 3: Draw.Calendar(g, x, y, size, color, sw); break;
            case 4: Draw.Users(g, x, y, size, color, sw); break;
            case 5: Draw.Card(g, x, y, size, color, sw); break;
            case 6: Draw.Wrench(g, x, y, size, color, sw); break;
            case 7: Draw.Chart(g, x, y, size, color, sw); break;
            default: Draw.Shield(g, x, y, size, color, sw); break;
        }
    }

    private static void DrawMain(Graphics g, PosterData d, float mx, float my, float mw, float windowBottom)
    {
        const float padX = 18f;
        float cx = mx + padX, cw = mw - padX * 2f;
        float statusTop = windowBottom - 24f;

        // --- Kırıntı (breadcrumb) + Yenile ---
        float rowY = my + 13f;
        const float crumbH = 26f;
        var crumbFont = Draw.SemiF(12f);
        const string crumbA = "AracKiralama14DB  /  ";
        float c1w = Draw.TextWidth(g, crumbA, crumbFont);
        Draw.TextInRect(g, crumbA, crumbFont, Draw.C(0x64748B), new RectangleF(cx, rowY, c1w + 6f, crumbH), StringAlignment.Near, StringAlignment.Center);
        Draw.TextInRect(g, "Araçlar", Draw.F(12f, FontStyle.Bold), Draw.C(0x0F172A), new RectangleF(cx + c1w, rowY, 120f, crumbH), StringAlignment.Near, StringAlignment.Center);

        var btnFont = Draw.F(12f, FontStyle.Bold);
        {
            float yenW = Draw.TextWidth(g, "Yenile", btnFont);
            float rw = 12f + 11f + 6f + yenW + 12f, rh = 26f;
            float rx = cx + cw - rw, ry = rowY;
            Draw.FillRound(g, rx, ry, rw, rh, 7f, Color.White);
            Draw.StrokeRound(g, rx + 0.5f, ry + 0.5f, rw - 1f, rh - 1f, 6.5f, Draw.C(0xDBE3EE), 1f);
            Draw.Refresh(g, rx + 12f, ry + (rh - 11f) / 2f, 11f, Draw.C(0x334155), 1.9f);
            Draw.TextInRect(g, "Yenile", btnFont, Draw.C(0x334155),
                new RectangleF(rx + 12f + 11f + 6f, ry, yenW + 6f, rh), StringAlignment.Near, StringAlignment.Center);
        }

        // --- Sayfa başlığı ---
        float h2Y = rowY + crumbH + 9f;
        Draw.Text(g, "Araçlar", Draw.F(22f, FontStyle.Bold), Draw.C(0x0F172A), cx, h2Y - 3.5f);
        float subY = h2Y + 29.5f + 2f;
        Draw.Text(g, "Filo listesi, segment filtreleri, özet görünümler ve bakım durumu yönetimi",
            Draw.F(12f), Draw.C(0x64748B), cx, subY);

        // --- Araç çubuğu ---
        float toolbarY = subY + 16f + 10f;
        float tcy = toolbarY + 17f;
        float tx = cx;

        // Arama kutusu
        Draw.FillRound(g, tx, tcy - 16f, 200f, 32f, 7f, Color.White);
        Draw.StrokeRound(g, tx + 0.75f, tcy - 16f + 0.75f, 200f - 1.5f, 32f - 1.5f, 6.5f, Draw.C(0x94A3B8), 1.5f);
        Draw.TextInRect(g, "Plaka veya durum ara...", Draw.F(12f), Draw.C(0x94A3B8),
            new RectangleF(tx + 10f, tcy - 16f, 180f, 32f), StringAlignment.Near, StringAlignment.Center);
        tx += 200f + 8f;

        // "Ara (sp_AracListele)" düğmesi
        {
            const string label = "Ara (sp_AracListele)";
            float tw = Draw.TextWidth(g, label, btnFont);
            float bw = 12f + 13f + 6f + tw + 12f;
            Draw.FillRound(g, tx, tcy - 16f, bw, 32f, 7f, Draw.C(0x1E293B));
            Draw.Search(g, tx + 12f + 0.5f, tcy - 6.5f, 12.5f, Color.White, 2.0f);
            Draw.TextInRect(g, label, btnFont, Color.White, new RectangleF(tx + 12f + 13f + 6f, tcy - 16f, tw + 6f, 32f), StringAlignment.Near, StringAlignment.Center);
            tx += bw + 8f;
        }

        // "Sadece müsait" onay kutusu
        {
            tx += 2f;
            float boxY = tcy - 7f;
            Draw.FillRound(g, tx, boxY, 14f, 14f, 3f, Color.White);
            Draw.StrokeRound(g, tx + 0.75f, boxY + 0.75f, 12.5f, 12.5f, 2.6f, Draw.C(0x94A3B8), 1.5f);
            var chkFont = Draw.SemiF(12.5f);
            const string label = "Sadece müsait";
            Draw.TextInRect(g, label, chkFont, Draw.C(0x334155), new RectangleF(tx + 20f, tcy - 16f, 140f, 32f), StringAlignment.Near, StringAlignment.Center);
            tx += 14f + 6f + Draw.TextWidth(g, label, chkFont) + 8f;
        }

        // "Bakıma Al" (kehribar)
        {
            const string label = "Bakıma Al";
            float tw = Draw.TextWidth(g, label, btnFont);
            float bw = 12f + 13f + 6f + tw + 12f;
            Draw.SoftShadow(g, tx, tcy - 16f, bw, 32f, 7f, 4f, 9f, 0.28f, Draw.C(0xF59E0B));
            Draw.FillRound(g, tx, tcy - 16f, bw, 32f, 7f, Draw.C(0xF59E0B));
            Draw.Wrench(g, tx + 12f + 0.5f, tcy - 6.5f, 12.5f, Color.White, 2.0f);
            Draw.TextInRect(g, label, btnFont, Color.White, new RectangleF(tx + 12f + 13f + 6f, tcy - 16f, tw + 6f, 32f), StringAlignment.Near, StringAlignment.Center);
            tx += bw + 8f;
        }

        // "Bakımdan Çıkar" (yeşil)
        {
            const string label = "Bakımdan Çıkar";
            float tw = Draw.TextWidth(g, label, btnFont);
            float bw = 12f + 13f + 6f + tw + 12f;
            Draw.SoftShadow(g, tx, tcy - 16f, bw, 32f, 7f, 4f, 9f, 0.26f, Draw.C(0x10B981));
            Draw.FillRound(g, tx, tcy - 16f, bw, 32f, 7f, Draw.C(0x10B981));
            Draw.Check(g, tx + 12f + 0.5f, tcy - 6.5f, 12.5f, Color.White, 2.3f);
            Draw.TextInRect(g, label, btnFont, Color.White, new RectangleF(tx + 12f + 13f + 6f, tcy - 16f, tw + 6f, 32f), StringAlignment.Near, StringAlignment.Center);
            tx += bw;
        }

        // Sağ not: Görünüm: Tüm Araçlar
        {
            var f1 = Draw.SemiF(12f);
            var f2 = Draw.F(12f, FontStyle.Bold);
            const string a = "Görünüm: ", b = "Tüm Araçlar";
            float wa = Draw.TextWidth(g, a, f1), wb = Draw.TextWidth(g, b, f2);
            float sx2 = cx + cw - (wa + wb);
            Draw.TextInRect(g, a, f1, Draw.C(0x475569), new RectangleF(sx2, tcy - 16f, wa + 6f, 32f), StringAlignment.Near, StringAlignment.Center);
            Draw.TextInRect(g, b, f2, Draw.C(0x0F172A), new RectangleF(sx2 + wa, tcy - 16f, wb + 6f, 32f), StringAlignment.Near, StringAlignment.Center);
        }

        // --- Segment hapları ---
        float pillsY = toolbarY + 34f + 10f;
        float pcy = pillsY + 16f;
        string[] pills = { "Tüm Araçlar", "Ekonomik", "Orta Segment", "Lüks Segment", "Fiyat Özeti", "Şube Özeti", "Performans", "Durum Logları" };
        float px = cx;
        var pillFont = Draw.F(12f, FontStyle.Bold);
        for (int i = 0; i < pills.Length; i++)
        {
            float pw = 12f + Draw.TextWidth(g, pills[i], pillFont) + 12f;
            if (i == 0)
            {
                Draw.SoftShadow(g, px, pcy - 15f, pw, 30f, 7f, 5f, 11f, 0.30f, Draw.C(0x2563EB));
                Draw.FillRoundGradient(g, px, pcy - 15f, pw, 30f, 7f, 0f, (0f, Draw.C(0x2563EB)), (1f, Draw.C(0x3B82F6)));
                Draw.TextInRect(g, pills[i], pillFont, Color.White, new RectangleF(px, pcy - 15f, pw, 30f));
            }
            else
            {
                Draw.FillRound(g, px, pcy - 15f, pw, 30f, 7f, Draw.C(0xE8EDF5));
                Draw.TextInRect(g, pills[i], pillFont, Draw.C(0x475569), new RectangleF(px, pcy - 15f, pw, 30f));
            }
            px += pw + 7f;
        }

        // --- Tablo kartı ---
        float cardY = pillsY + 32f + 10f;
        float cardH = statusTop - cardY;
        Draw.FillRound(g, cx, cardY, cw, cardH, 10f, Color.White);

        var state = g.Save();
        using (var clip = Draw.RoundRect(cx, cardY, cw, cardH, 10f)) g.SetClip(clip, CombineMode.Intersect);

        float tableX = cx + 1f, tableW = cw - 2f;
        float[] cols = { 93f, 130f, 158f, 212f, 107f, 99f, 68f, 130f, 115f };
        float headY = cardY + 1f;
        const float headH = 31f;
        using (var b = new SolidBrush(Draw.C(0xF8FAFC))) g.FillRectangle(b, tableX, headY, tableW, headH);

        string[] headers = { "Araç No", "Plaka", "Marka", "Model", "Vites", "Yakıt", "Yıl", "Günlük Ücret", "Durum" };
        StringAlignment[] aligns =
        {
            StringAlignment.Center, StringAlignment.Near, StringAlignment.Near, StringAlignment.Near, StringAlignment.Near,
            StringAlignment.Near, StringAlignment.Center, StringAlignment.Far, StringAlignment.Near
        };
        var headFont = Draw.F(11f, FontStyle.Bold);
        float hx = tableX;
        for (int c = 0; c < headers.Length; c++)
        {
            Draw.TextInRect(g, headers[c], headFont, Draw.C(0x64748B),
                new RectangleF(hx + 8f, headY, cols[c] - 16f, headH), aligns[c], StringAlignment.Center);
            hx += cols[c];
        }
        using (var pen = new Pen(Draw.C(0xE2E8F0), 1f))
            g.DrawLine(pen, tableX, headY + headH - 0.5f, tableX + tableW, headY + headH - 0.5f);

        float trY = headY + headH;
        const float rowH = 32f;
        var cellFont = Draw.F(11.5f);
        var boldCell = Draw.F(11.5f, FontStyle.Bold);
        for (int r = 0; r < d.Araclar.Count; r++)
        {
            var a = d.Araclar[r];
            bool selected = r == 0;
            Color rowBg = selected ? Draw.C(0xDBEAFE) : (r % 2 == 1 ? Draw.C(0xFAFBFD) : Color.White);
            using (var b = new SolidBrush(rowBg)) g.FillRectangle(b, tableX, trY, tableW, rowH);
            using (var pen = new Pen(selected ? Draw.C(0xBFDBFE) : Draw.C(0xF1F5F9), 1f))
                g.DrawLine(pen, tableX, trY + rowH - 0.5f, tableX + tableW, trY + rowH - 0.5f);

            float x = tableX;
            void Cell(string text, int col, Font font, StringAlignment align)
            {
                Draw.TextInRect(g, text, font, Draw.C(0x0F172A),
                    new RectangleF(x + 8f, trY, cols[col] - 16f, rowH), align, StringAlignment.Center);
            }

            Cell(a.AracID.ToString(), 0, cellFont, StringAlignment.Center); x += cols[0];
            Cell(a.Plaka, 1, boldCell, StringAlignment.Near); x += cols[1];
            Cell(a.Marka, 2, cellFont, StringAlignment.Near); x += cols[2];
            Cell(a.Model, 3, cellFont, StringAlignment.Near); x += cols[3];
            Cell(a.Vites, 4, cellFont, StringAlignment.Near); x += cols[4];
            Cell(a.Yakit, 5, cellFont, StringAlignment.Near); x += cols[5];
            Cell(a.Yil.ToString(), 6, cellFont, StringAlignment.Center); x += cols[6];
            Cell(a.GunlukUcret.ToString("N2", Tr), 7, cellFont, StringAlignment.Far); x += cols[7];

            DrawDurumCell(g, a.Durum, x + 8f, trY, rowH, boldCell);
            trY += rowH;
        }

        g.Restore(state);
        Draw.StrokeRound(g, cx + 0.5f, cardY + 0.5f, cw - 1f, cardH - 1f, 9.5f, Draw.C(0xE2E8F0), 1f);

        // --- Durum çubuğu ---
        using (var b = new SolidBrush(Draw.C(0xEEF2F7))) g.FillRectangle(b, mx, statusTop, mw, 24f);
        using (var pen = new Pen(Draw.C(0xE2E8F0), 1f)) g.DrawLine(pen, mx, statusTop + 0.5f, mx + mw, statusTop + 0.5f);

        const float sbH = 24f;
        var f11 = Draw.F(11f);
        var f11b = Draw.F(11f, FontStyle.Bold);
        const string sA = "Tüm Araçlar";
        float sAw = Draw.TextWidth(g, sA, f11b);
        Draw.TextInRect(g, sA, f11b, Draw.C(0x0F172A), new RectangleF(cx, statusTop, sAw + 6f, sbH), StringAlignment.Near, StringAlignment.Center);
        Draw.TextInRect(g, $" · {d.Araclar.Count} kayıt", f11, Draw.C(0x64748B), new RectangleF(cx + sAw, statusTop, 150f, sbH), StringAlignment.Near, StringAlignment.Center);

        (string label, Color dot)[] legend =
        {
            ($"{d.MusaitSayisi} Müsait", Draw.C(0x10B981)),
            ($"{d.KiradaSayisi} Kirada", Draw.C(0x3B82F6)),
            ($"{d.BakimdaSayisi} Bakımda", Draw.C(0xF59E0B))
        };
        var semi11 = Draw.SemiF(11f);
        float[] lw = new float[legend.Length];
        float total = 0;
        for (int i = 0; i < legend.Length; i++)
        {
            lw[i] = 6f + 5f + Draw.TextWidth(g, legend[i].label, semi11);
            total += lw[i] + (i > 0 ? 14f : 0f);
        }
        float lx = cx + cw - total;
        float scy = statusTop + sbH / 2f;
        for (int i = 0; i < legend.Length; i++)
        {
            using (var b = new SolidBrush(legend[i].dot)) g.FillEllipse(b, lx, scy - 3f, 6f, 6f);
            Draw.TextInRect(g, legend[i].label, semi11, Draw.C(0x64748B),
                new RectangleF(lx + 11f, statusTop, lw[i] - 11f + 6f, sbH), StringAlignment.Near, StringAlignment.Center);
            lx += lw[i] + 14f;
        }
    }

    private static void DrawDurumCell(Graphics g, string durum, float x, float rowY, float rowH, Font font)
    {
        (Color text, Color dot) = durum switch
        {
            "Müsait" => (Draw.C(0x059669), Draw.C(0x10B981)),
            "Kirada" => (Draw.C(0x2563EB), Draw.C(0x3B82F6)),
            "Bakımda" => (Draw.C(0xB45309), Draw.C(0xF59E0B)),
            _ => (Draw.C(0x475569), Draw.C(0x94A3B8))
        };
        float cy = rowY + rowH / 2f;
        using (var b = new SolidBrush(dot)) g.FillEllipse(b, x, cy - 3f, 6f, 6f);
        Draw.TextInRect(g, durum, font, text, new RectangleF(x + 11f, rowY, 100f, rowH), StringAlignment.Near, StringAlignment.Center);
    }

    // ================================================================== Sağ panel

    private static void DrawPanel(Graphics g, PosterData d)
    {
        float px = SlideRight - PanelW; // 1424
        float py = ContentTop, pw = PanelW, ph = ContentBottom - ContentTop;

        Draw.SoftShadow(g, px, py, pw, ph, 16f, 26f, 66f, 0.55f);

        var state = g.Save();
        using (var clip = Draw.RoundRect(px, py, pw, ph, 16f)) g.SetClip(clip, CombineMode.Intersect);
        // Panel zemini (CSS 165deg, yarı saydam lacivert)
        Draw.FillRoundGradient(g, px, py, pw, ph, 0f, 75f, (0f, Draw.C(0x1E293B, 209)), (1f, Draw.C(0x0F172A, 219)));
        // Sağ üst turkuaz ışık
        Draw.RadialGlow(g, px + pw - 40f, py + 10f, 81.6f, 81.6f, Draw.C(0x2DD4BF, 51));
        // Üstte ince iç parlama
        using (var hl = new LinearGradientBrush(new RectangleF(px, py, pw, 46f),
                   Color.FromArgb(20, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90f))
        {
            g.FillRectangle(hl, px, py, pw, 46f);
        }
        g.Restore(state);
        Draw.StrokeRound(g, px + 0.5f, py + 0.5f, pw - 1f, ph - 1f, 15.5f, Draw.C(0x94A3B8, 61), 1f);

        float x0 = px + 22f, w0 = pw - 44f; // 1446 .. 1834
        float y = py + 22f;                 // 182

        // --- Başlık satırı: YENİ rozeti + SQL Düzeltmeleri ---
        var badgeFont = Draw.F(11f, FontStyle.Bold);
        const float badgeLs = 1.3f;
        float badgeTw = Draw.SpacedWidth(g, "YENİ", badgeFont, badgeLs);
        const float bh = 25f;
        float bw = 10f + 6f + 6f + badgeTw + 10f;
        Draw.FillRound(g, x0, y, bw, bh, bh / 2f, Draw.C(0xF472B6, 41));
        Draw.StrokeRound(g, x0 + 0.5f, y + 0.5f, bw - 1f, bh - 1f, (bh - 1f) / 2f, Draw.C(0xF472B6, 107), 1f);
        float bcy = y + bh / 2f;
        Draw.RadialGlow(g, x0 + 13f, bcy, 8f, 8f, Draw.C(0xF472B6, 140));
        using (var b = new SolidBrush(Draw.C(0xF472B6))) g.FillEllipse(b, x0 + 10f, bcy - 3f, 6f, 6f);
        float bth = badgeFont.GetHeight(g);
        Draw.SpacedText(g, "YENİ", badgeFont, Draw.C(0xF9A8D4), x0 + 10f + 6f + 6f, bcy - bth / 2f, badgeLs);
        Draw.TextInRect(g, "SQL Düzeltmeleri", Draw.F(12f, FontStyle.Bold), Draw.C(0x7DD3FC),
            new RectangleF(x0 + bw + 10f, y, 220f, bh), StringAlignment.Near, StringAlignment.Center);

        // --- Panel başlığı ---
        y += bh + 11f;
        Draw.Text(g, "Veritabanı Tutarlılığı", Draw.F(22f, FontStyle.Bold), Color.White, x0, y);
        y += 29.5f + 5f;

        // --- Alt açıklama: kod etiketi + açıklama ---
        var codeFont = Draw.MonoF(11.5f);
        const string code = "SQL_Duzeltmeler.sql";
        float codeW = Draw.TextWidth(g, code, codeFont) + 10f;
        const float chipH = 18f;
        Draw.FillRound(g, x0, y + 0.5f, codeW, chipH, 4f, Draw.C(0x38BDF8, 26));
        Draw.TextInRect(g, code, codeFont, Draw.C(0x7DD3FC), new RectangleF(x0 + 5f, y + 0.5f, codeW - 10f + 6f, chipH), StringAlignment.Near, StringAlignment.Center);

        var subFont = Draw.F(12.5f);
        const float subLh = 17.5f;
        Draw.Text(g, "— tek betikle uygulanan düzeltmeler ve", subFont, Draw.C(0x93A5BF), x0 + codeW + 4f, y + 0.5f);
        Draw.Text(g, "tutarlı veri", subFont, Draw.C(0x93A5BF), x0, y + 0.5f + subLh);
        y += subLh * 2f + 14f;

        // --- Ayırıcı ---
        using (var pen = new Pen(Draw.C(0x94A3B8, 46), 1f)) g.DrawLine(pen, x0, y, x0 + w0, y);
        y += 1f + 12f;

        // --- Düzeltme listesi ---
        var fixTitle = Draw.F(13.5f, FontStyle.Bold);
        var fixDesc = Draw.F(11.5f);
        var fixBold = Draw.SemiF(11.5f);
        Color cTitle = Draw.C(0xF1F5F9), cDesc = Draw.C(0x94A3B8), cBold = Draw.C(0xCBD5E1);
        const float tLh = 16.3f, dLh = 15.9f, itemGap = 10f;
        float dx0 = x0 + 31f, dw0 = w0 - 31f;

        var items = new (string title, Span[] desc)[]
        {
            ("Kanonik Türkçe durumlar", new[]
            {
                new Span("Aktif · Tamamlandı · İptal", fixBold, cBold),
                new Span("  —  ", fixDesc, cDesc),
                new Span("Müsait · Kirada · Bakımda", fixBold, cBold),
                new Span(" · CHECK kısıtlarıyla güvence altında", fixDesc, cDesc)
            }),
            ("Yarı açık çakışma kuralı", new[]
            {
                new Span("[Başlangıç, Bitiş)", fixBold, cBold),
                new Span(" aralığı — aynı gün devir serbest, aktif kayıtlar dışındakiler engel değil", fixDesc, cDesc)
            }),
            ("Temiz ve tutarlı veri", new[]
            {
                new Span("Mükerrer aktif kiralamalar kapatıldı · ödeme ve ek hizmet ", fixDesc, cDesc),
                new Span("#87", fixBold, cBold),
                new Span(" kaydına bağlandı · ", fixDesc, cDesc),
                new Span("31/31", fixBold, cBold),
                new Span(" bakım tamamlandı", fixDesc, cDesc)
            }),
            ("KPI ve raporlar gerçek veriden", new[]
            {
                new Span("Aktif kiralama, bekleyen rezervasyon, ciro ve ", fixDesc, cDesc),
                new Span("En Çok Kiralayan Müşteriler", fixBold, cBold),
                new Span(" hesaplanıyor", fixDesc, cDesc)
            }),
            ("Güvenli işlem akışları", new[]
            {
                new Span("Tamamlama, süre uzatma, bakım, rezervasyon ve dönüştürme adımları durum + çakışma kontrollü", fixDesc, cDesc)
            })
        };

        foreach (var (title, desc) in items)
        {
            float ccx = x0 + 10.5f, ccy = y + 1f + 10.5f;
            using (var tb = new SolidBrush(Draw.C(0x10B981, 41))) g.FillEllipse(tb, ccx - 10.5f, ccy - 10.5f, 21f, 21f);
            using (var pen = new Pen(Draw.C(0x34D399, 115), 1f)) g.DrawEllipse(pen, ccx - 10f, ccy - 10f, 20f, 20f);
            Draw.Check(g, ccx - 5.5f, ccy - 5.5f, 11f, Draw.C(0x34D399), 2.3f);

            Draw.Text(g, title, fixTitle, cTitle, dx0, y);
            float yEnd = Draw.RichText(g, desc, dx0, y + tLh + 2f, dw0, dLh);
            y = yEnd + itemGap;
        }
        y += 2f;

        // --- Çakışma testi kutusu ---
        {
            const float padX = 13f, padY = 11f, titleH = 17f, descLh = 16.5f;
            float innerX = x0 + padX, innerW = w0 - padX * 2f;
            float boxH = padY + titleH + 4f + descLh * 2f + padY;
            Draw.FillRound(g, x0, y, w0, boxH, 10f, Draw.C(0x10B981, 26));
            Draw.StrokeRound(g, x0 + 0.5f, y + 0.5f, w0 - 1f, boxH - 1f, 9.5f, Draw.C(0x34D399, 82), 1f);

            Draw.Check(g, innerX, y + padY + 3f, 11f, Draw.C(0x6EE7B7), 2.3f);
            Draw.Text(g, "ÇAKIŞMA TESTİ — BAŞARILI", Draw.F(12.5f, FontStyle.Bold), Draw.C(0x6EE7B7), innerX + 18f, y + padY);

            var td = new[]
            {
                new Span("Adım 1: ", Draw.F(11.5f), Draw.C(0xA7F3D0)),
                new Span("0 çakışan kayıt", fixBold, Color.White),
                new Span(" · Adım 3: ", Draw.F(11.5f), Draw.C(0xA7F3D0)),
                new Span("Hata 50002", fixBold, Color.White),
                new Span(" — “Bu araç seçilen tarih aralığında zaten kirada veya rezerve.”", Draw.F(11.5f), Draw.C(0xA7F3D0))
            };
            Draw.RichText(g, td, innerX, y + padY + titleH + 4f, innerW, descLh);
        }

        // --- Alt istatistik kutuları ---
        float statBottom = py + ph - 20f;
        const float colGap = 8f, labelLs = 0.5f, labelLh = 11.9f;
        float statW = (w0 - colGap * 3f) / 4f;
        (string n, string l)[] stats =
        {
            (PosterData.DuzeltilenSakliYordam.ToString(), "SAKLI YORDAM"),
            (PosterData.DuzeltilenTetikleyici.ToString(), "TETİKLEYİCİ"),
            (PosterData.DuzeltilenGorunum.ToString(), "GÖRÜNÜM"),
            (PosterData.EklenenCheckKisiti.ToString(), "CHECK KISITI")
        };
        var labelFont = Draw.F(9.5f, FontStyle.Bold);
        var labelLines = new List<string>[stats.Length];
        float maxLabelH = 0;
        for (int i = 0; i < stats.Length; i++)
        {
            labelLines[i] = WrapSpaced(g, stats[i].l, labelFont, labelLs, statW - 10f);
            maxLabelH = Math.Max(maxLabelH, labelLines[i].Count * labelLh);
        }
        float statH = 9f + 22f + 4f + maxLabelH + 8f;
        float statY = statBottom - statH;
        for (int i = 0; i < stats.Length; i++)
        {
            float sx = x0 + i * (statW + colGap);
            Draw.FillRound(g, sx, statY, statW, statH, 10f, Draw.C(0x94A3B8, 20));
            Draw.StrokeRound(g, sx + 0.5f, statY + 0.5f, statW - 1f, statH - 1f, 9.5f, Draw.C(0x94A3B8, 46), 1f);
            Draw.TextInRect(g, stats[i].n, Draw.F(21f, FontStyle.Bold), Color.White,
                new RectangleF(sx, statY + 9f, statW, 22f), StringAlignment.Center, StringAlignment.Center);

            float ly = statY + 9f + 22f + 4f;
            float fontH = labelFont.GetHeight(g);
            foreach (string line in labelLines[i])
            {
                float lw2 = Draw.SpacedWidth(g, line, labelFont, labelLs);
                Draw.SpacedText(g, line, labelFont, Draw.C(0x93A5BF), sx + (statW - lw2) / 2f, ly + (labelLh - fontH) / 2f, labelLs);
                ly += labelLh;
            }
        }
    }

    private static List<string> WrapSpaced(Graphics g, string text, Font font, float spacing, float maxWidth)
    {
        var lines = new List<string>();
        string cur = "";
        foreach (string w in text.Split(' '))
        {
            string cand = cur.Length == 0 ? w : cur + " " + w;
            if (cur.Length > 0 && Draw.SpacedWidth(g, cand, font, spacing) > maxWidth + 0.05f)
            {
                lines.Add(cur);
                cur = w;
            }
            else
            {
                cur = cand;
            }
        }
        if (cur.Length > 0) lines.Add(cur);
        return lines;
    }

    // ================================================================== Alt bilgi şeridi

    private static void DrawFooter(Graphics g, PosterData d)
    {
        var f = Draw.F(13.5f);
        var fb = Draw.SemiF(13.5f);
        Color baseC = Draw.C(0x93A5BF), boldC = Draw.C(0xC7D5E8), sepC = Draw.C(0x3B82F6), okC = Draw.C(0x6EE7B7);
        const float sepGap = 12f;

        var segs = new List<(float gap, string text, Font font, Color color)>();
        void Add(string text, Font font, Color color, float gapBefore = 0f) => segs.Add((gapBefore, text, font, color));

        Add($"{d.MusaitSayisi} Müsait · {d.KiradaSayisi} Kirada", fb, boldC);
        Add("•", fb, sepC, sepGap);
        Add($"{d.KiralamaToplam} kiralama", fb, boldC, sepGap);
        Add($" ({d.TamamlananSayisi} Tamamlandı · {d.AktifSayisi} Aktif · {d.IptalSayisi} İptal)", f, baseC);
        Add("•", fb, sepC, sepGap);
        Add($"Toplam Ciro {d.CiroText}", fb, boldC, sepGap);
        Add("•", fb, sepC, sepGap);
        Add("Çakışma Testi: Hata 50002", fb, okC, sepGap);

        const float checkGap = 6f, checkSize = 13f;
        float total = checkGap + checkSize;
        foreach (var s in segs) total += s.gap + Draw.TextWidth(g, s.text, s.font);

        float x = (W - total) / 2f;
        float y = 1044f;
        float lineH = f.GetHeight(g);
        foreach (var s in segs)
        {
            x += s.gap;
            Draw.Text(g, s.text, s.font, s.color, x, y);
            x += Draw.TextWidth(g, s.text, s.font);
        }
        Draw.Check(g, x + checkGap, y + lineH / 2f - checkSize / 2f, checkSize, okC, 2.4f);
    }
}
