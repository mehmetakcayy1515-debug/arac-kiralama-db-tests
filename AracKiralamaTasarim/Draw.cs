using System.Drawing.Drawing2D;

namespace AracKiralamaTasarim;

/// <summary>Bir metin parçası (farklı renk/kalınlıkta zengin metin satırları için).</summary>
internal readonly record struct Span(string Text, Font Font, Color Color);

/// <summary>
/// GDI+ (System.Drawing) çizim yardımcıları: yuvarlatılmış dikdörtgenler, gradyanlar,
/// yumuşak gölgeler, radyal ışıklar, zengin metin ve vektör ikonlar.
/// Tüm koordinatlar 1920×1080 mantıksal tuvalde kullanılır.
/// </summary>
internal static class Draw
{
    public const string Ui = "Segoe UI";
    public const string Semi = "Segoe UI Semibold";
    public const string Mono = "Consolas";

    private static readonly Dictionary<string, Font> FontCache = new();
    private static readonly StringFormat SfNear = MakeSf(StringAlignment.Near);
    private static readonly StringFormat SfMeasure = MakeSf(StringAlignment.Near, true);

    // ------------------------------------------------------------------ Fontlar

    public static Font F(float px, FontStyle style = FontStyle.Regular) => GetFont(Ui, px, style);
    public static Font SemiF(float px) => GetFont(Semi, px, FontStyle.Regular);
    public static Font MonoF(float px, FontStyle style = FontStyle.Regular) => GetFont(Mono, px, style);

    private static Font GetFont(string family, float px, FontStyle style)
    {
        string key = $"{family}|{px:0.##}|{(int)style}";
        if (!FontCache.TryGetValue(key, out var f))
        {
            f = new Font(family, px, style, GraphicsUnit.Pixel);
            FontCache[key] = f;
        }
        return f;
    }

    private static StringFormat MakeSf(StringAlignment align, bool measureTrailing = false) => new(StringFormat.GenericTypographic)
    {
        Alignment = align,
        LineAlignment = StringAlignment.Near,
        FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip |
                      (measureTrailing ? StringFormatFlags.MeasureTrailingSpaces : 0)
    };

    // ------------------------------------------------------------------ Renkler

    public static Color C(int rgb, int alpha = 255) =>
        Color.FromArgb(alpha, (rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF);

    // ------------------------------------------------------------------ Metin

    public static float TextWidth(Graphics g, string s, Font f) => g.MeasureString(s, f, 100000, SfMeasure).Width;

    public static void Text(Graphics g, string s, Font f, Color color, float x, float y)
    {
        using var b = new SolidBrush(color);
        g.DrawString(s, f, b, x, y, SfNear);
    }

    public static void Text(Graphics g, string s, Font f, Brush brush, float x, float y) =>
        g.DrawString(s, f, brush, x, y, SfNear);

    public static void TextRight(Graphics g, string s, Font f, Color color, float right, float y) =>
        Text(g, s, f, color, right - TextWidth(g, s, f), y);

    /// <summary>Metni verilen dikdörtgenin içine yatay/dikey hizalar.</summary>
    public static void TextInRect(Graphics g, string s, Font f, Color color, RectangleF rect,
        StringAlignment h = StringAlignment.Center, StringAlignment v = StringAlignment.Center)
    {
        using var b = new SolidBrush(color);
        using var sf = new StringFormat(StringFormat.GenericTypographic)
        {
            Alignment = h,
            LineAlignment = v,
            FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip
        };
        g.DrawString(s, f, b, rect, sf);
    }

    /// <summary>Harf aralıklı (letter-spacing) metin genişliği.</summary>
    public static float SpacedWidth(Graphics g, string s, Font f, float spacing)
    {
        float w = 0;
        foreach (char ch in s) w += TextWidth(g, ch.ToString(), f);
        return w + spacing * Math.Max(0, s.Length - 1);
    }

    /// <summary>Harf aralıklı metin (rozet / eyebrow yazıları).</summary>
    public static void SpacedText(Graphics g, string s, Font f, Color color, float x, float y, float spacing)
    {
        using var b = new SolidBrush(color);
        float cx = x;
        foreach (char ch in s)
        {
            string t = ch.ToString();
            g.DrawString(t, f, b, cx, y, SfNear);
            cx += TextWidth(g, t, f) + spacing;
        }
    }

    /// <summary>
    /// Farklı renk/kalınlıktaki parçaları tek paragraf gibi kelime kelime sararak çizer.
    /// Dönen değer: bir sonraki satırın üst y koordinatı.
    /// </summary>
    public static float RichText(Graphics g, IReadOnlyList<Span> spans, float x, float y, float maxWidth, float lineHeight)
    {
        float startX = x, curX = x, curY = y, pending = 0;
        bool hasContent = false;
        foreach (var span in spans)
        {
            string s = span.Text;
            int i = 0;
            while (i < s.Length)
            {
                bool ws = char.IsWhiteSpace(s[i]);
                int j = i;
                while (j < s.Length && char.IsWhiteSpace(s[j]) == ws) j++;
                string tok = s.Substring(i, j - i);
                i = j;

                if (ws)
                {
                    if (hasContent) pending += TextWidth(g, tok, span.Font);
                    continue;
                }

                float w = TextWidth(g, tok, span.Font);
                if (hasContent && curX + pending + w > startX + maxWidth + 0.05f)
                {
                    curX = startX;
                    curY += lineHeight;
                    pending = 0;
                    hasContent = false;
                }
                curX += pending;
                pending = 0;
                using (var b = new SolidBrush(span.Color)) g.DrawString(tok, span.Font, b, curX, curY, SfNear);
                curX += w;
                hasContent = true;
            }
        }
        return curY + lineHeight;
    }

    // ------------------------------------------------------------------ Şekiller

    public static GraphicsPath RoundRect(float x, float y, float w, float h, float r)
    {
        var p = new GraphicsPath();
        float d = Math.Min(r * 2f, Math.Min(w, h));
        if (d <= 0.01f)
        {
            p.AddRectangle(new RectangleF(x, y, w, h));
            return p;
        }
        p.AddArc(x, y, d, d, 180, 90);
        p.AddArc(x + w - d, y, d, d, 270, 90);
        p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
        p.AddArc(x, y + h - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static void FillRound(Graphics g, float x, float y, float w, float h, float r, Color color)
    {
        using var p = RoundRect(x, y, w, h, r);
        using var b = new SolidBrush(color);
        g.FillPath(b, p);
    }

    public static void StrokeRound(Graphics g, float x, float y, float w, float h, float r, Color color, float width = 1f)
    {
        using var p = RoundRect(x, y, w, h, r);
        using var pen = new Pen(color, width);
        g.DrawPath(pen, p);
    }

    /// <summary>Yuvarlatılmış dikdörtgeni doğrusal gradyanla doldurur. Açı: GDI+ (0 = soldan sağa, 90 = yukarıdan aşağıya).</summary>
    public static void FillRoundGradient(Graphics g, float x, float y, float w, float h, float r, float angle,
        params (float pos, Color color)[] stops)
    {
        using var p = RoundRect(x, y, w, h, r);
        using var br = MakeGradient(new RectangleF(x, y, w, h), angle, stops);
        g.FillPath(br, p);
    }

    public static LinearGradientBrush MakeGradient(RectangleF rect, float angle, params (float pos, Color color)[] stops)
    {
        var br = new LinearGradientBrush(rect, stops[0].color, stops[^1].color, angle);
        if (stops.Length > 2)
        {
            var cb = new ColorBlend(stops.Length);
            for (int i = 0; i < stops.Length; i++)
            {
                cb.Colors[i] = stops[i].color;
                cb.Positions[i] = stops[i].pos;
            }
            br.InterpolationColors = cb;
        }
        return br;
    }

    /// <summary>Yumuşak gölge: aynı şeklin genişleyen kopyaları düşük alfa ile üst üste çizilir.</summary>
    public static void SoftShadow(Graphics g, float x, float y, float w, float h, float radius,
        float dy, float blur, float opacity, Color? tint = null)
    {
        Color col = tint ?? Color.Black;
        const int steps = 16;
        for (int i = steps; i >= 1; i--)
        {
            float t = i / (float)steps;
            float grow = blur * t;
            float k = 1f - t;
            int a = (int)Math.Round(255 * opacity * 3.2f * Math.Pow(k, 1.4) / steps);
            if (a <= 0) continue;
            var c = Color.FromArgb(Math.Min(255, a), col.R, col.G, col.B);
            using var p = RoundRect(x - grow, y - grow + dy, w + grow * 2f, h + grow * 2f, radius + grow);
            using var b = new SolidBrush(c);
            g.FillPath(b, p);
        }
    }

    /// <summary>Merkezde renkli, kenara doğru saydamlaşan eliptik radyal ışık.</summary>
    public static void RadialGlow(Graphics g, float cx, float cy, float rx, float ry, Color center)
    {
        var rect = new RectangleF(cx - rx, cy - ry, rx * 2f, ry * 2f);
        using var path = new GraphicsPath();
        path.AddEllipse(rect);
        using var br = new PathGradientBrush(path)
        {
            CenterPoint = new PointF(cx, cy),
            CenterColor = center,
            SurroundColors = new[] { Color.FromArgb(0, center.R, center.G, center.B) }
        };
        g.FillPath(br, path);
    }

    // ------------------------------------------------------------------ İkonlar (24 birimlik tasarım kutusu)

    private static Pen PenOf(Color color, float width) => new(color, width)
    {
        StartCap = LineCap.Round,
        EndCap = LineCap.Round,
        LineJoin = LineJoin.Round
    };

    private static void Icon(Graphics g, float x, float y, float size, Action<Graphics, float> body)
    {
        var state = g.Save();
        g.TranslateTransform(x, y);
        g.ScaleTransform(size / 24f, size / 24f);
        body(g, 24f / size);
        g.Restore(state);
    }

    private static void Polyline(Graphics g, Pen pen, params float[] xy)
    {
        for (int i = 0; i + 3 < xy.Length; i += 2)
            g.DrawLine(pen, xy[i], xy[i + 1], xy[i + 2], xy[i + 3]);
    }

    /// <summary>Otomobil (yan görünüm, dış çizgi + tekerlekler).</summary>
    public static void Car(Graphics g, float x, float y, float size, Color color, float strokePx = 1.8f)
    {
        Icon(g, x, y, size, (gg, unit) =>
        {
            using var pen = PenOf(color, strokePx * unit);
            using var cabin = new GraphicsPath();
            cabin.AddLine(4.8f, 10.6f, 6.5f, 6.6f);
            cabin.AddBezier(6.5f, 6.6f, 6.9f, 5.7f, 7.6f, 5.3f, 8.5f, 5.3f);
            cabin.AddLine(8.5f, 5.3f, 15.5f, 5.3f);
            cabin.AddBezier(15.5f, 5.3f, 16.4f, 5.3f, 17.1f, 5.7f, 17.5f, 6.6f);
            cabin.AddLine(17.5f, 6.6f, 19.2f, 10.6f);
            gg.DrawPath(pen, cabin);

            using var body = RoundRect(2.3f, 10.6f, 19.4f, 7.1f, 1.7f);
            gg.DrawPath(pen, body);

            using var b = new SolidBrush(color);
            gg.FillEllipse(b, 4.9f, 15.3f, 4.2f, 4.2f);
            gg.FillEllipse(b, 14.9f, 15.3f, 4.2f, 4.2f);
        });
    }

    public static void Dashboard(Graphics g, float x, float y, float size, Color color, float strokePx = 1.8f)
    {
        Icon(g, x, y, size, (gg, unit) =>
        {
            using var pen = PenOf(color, strokePx * unit);
            float[,] rects = { { 3, 3, 7, 9 }, { 14, 3, 7, 5 }, { 14, 12, 7, 9 }, { 3, 16, 7, 5 } };
            for (int i = 0; i < 4; i++)
            {
                using var p = RoundRect(rects[i, 0], rects[i, 1], rects[i, 2], rects[i, 3], 1.4f);
                gg.DrawPath(pen, p);
            }
        });
    }

    public static void Document(Graphics g, float x, float y, float size, Color color, float strokePx = 1.8f)
    {
        Icon(g, x, y, size, (gg, unit) =>
        {
            using var pen = PenOf(color, strokePx * unit);
            using var p = RoundRect(4.5f, 3f, 15f, 18f, 2.2f);
            gg.DrawPath(pen, p);
            Polyline(gg, pen, 14f, 3.3f, 14f, 8.4f, 19.3f, 8.4f);
            gg.DrawLine(pen, 8f, 13f, 16f, 13f);
            gg.DrawLine(pen, 8f, 17f, 16f, 17f);
        });
    }

    public static void Calendar(Graphics g, float x, float y, float size, Color color, float strokePx = 1.8f)
    {
        Icon(g, x, y, size, (gg, unit) =>
        {
            using var pen = PenOf(color, strokePx * unit);
            using var p = RoundRect(3.5f, 5f, 17f, 16f, 2.2f);
            gg.DrawPath(pen, p);
            gg.DrawLine(pen, 8f, 3f, 8f, 7f);
            gg.DrawLine(pen, 16f, 3f, 16f, 7f);
            gg.DrawLine(pen, 3.5f, 10.5f, 20.5f, 10.5f);
        });
    }

    public static void Users(Graphics g, float x, float y, float size, Color color, float strokePx = 1.8f)
    {
        Icon(g, x, y, size, (gg, unit) =>
        {
            using var pen = PenOf(color, strokePx * unit);
            gg.DrawEllipse(pen, 5.6f, 4.2f, 6.8f, 6.8f);
            using var body = new GraphicsPath();
            body.AddBezier(2.5f, 20.5f, 2.5f, 16.2f, 5.2f, 13.4f, 9f, 13.4f);
            body.AddBezier(9f, 13.4f, 12.8f, 13.4f, 15.5f, 16.2f, 15.5f, 20.5f);
            gg.DrawPath(pen, body);
            using var head2 = new GraphicsPath();
            head2.AddArc(14.6f, 4.2f, 6.6f, 6.8f, -85f, 170f);
            gg.DrawPath(pen, head2);
            using var body2 = new GraphicsPath();
            body2.AddBezier(17.4f, 13.7f, 19.6f, 14.5f, 21.2f, 16.8f, 21.2f, 19.4f);
            gg.DrawPath(pen, body2);
        });
    }

    public static void Card(Graphics g, float x, float y, float size, Color color, float strokePx = 1.8f)
    {
        Icon(g, x, y, size, (gg, unit) =>
        {
            using var pen = PenOf(color, strokePx * unit);
            using var p = RoundRect(2.5f, 5f, 19f, 14f, 2.4f);
            gg.DrawPath(pen, p);
            gg.DrawLine(pen, 2.6f, 10f, 21.4f, 10f);
        });
    }

    public static void Wrench(Graphics g, float x, float y, float size, Color color, float strokePx = 1.8f)
    {
        Icon(g, x, y, size, (gg, unit) =>
        {
            using var pen = PenOf(color, strokePx * unit);
            gg.DrawArc(pen, 11.4f, 3.4f, 9f, 9f, -15f, 300f);
            gg.DrawLine(pen, 12.9f, 11.1f, 4.3f, 19.7f);
        });
    }

    public static void Chart(Graphics g, float x, float y, float size, Color color, float strokePx = 1.8f)
    {
        Icon(g, x, y, size, (gg, unit) =>
        {
            using var pen = PenOf(color, strokePx * unit);
            Polyline(gg, pen, 3.5f, 3.5f, 3.5f, 20.5f, 20.5f, 20.5f);
            Polyline(gg, pen, 7.5f, 15.5f, 11f, 10.5f, 14f, 13.5f, 19f, 6.5f);
        });
    }

    public static void Shield(Graphics g, float x, float y, float size, Color color, float strokePx = 1.8f)
    {
        Icon(g, x, y, size, (gg, unit) =>
        {
            using var pen = PenOf(color, strokePx * unit);
            using var shield = new GraphicsPath();
            shield.AddLine(12f, 2.5f, 20f, 5.5f);
            shield.AddLine(20f, 5.5f, 20f, 12f);
            shield.AddBezier(20f, 12f, 20f, 17.4f, 15.6f, 20.4f, 12f, 21.8f);
            shield.AddBezier(12f, 21.8f, 8.4f, 20.4f, 4f, 17.4f, 4f, 12f);
            shield.AddLine(4f, 12f, 4f, 5.5f);
            shield.CloseFigure();
            gg.DrawPath(pen, shield);
            Polyline(gg, pen, 8.6f, 12f, 11f, 14.4f, 15.5f, 9.2f);
        });
    }

    public static void Search(Graphics g, float x, float y, float size, Color color, float strokePx = 2f)
    {
        Icon(g, x, y, size, (gg, unit) =>
        {
            using var pen = PenOf(color, strokePx * unit);
            gg.DrawEllipse(pen, 3.5f, 3.5f, 12.5f, 12.5f);
            gg.DrawLine(pen, 14.6f, 14.6f, 20.5f, 20.5f);
        });
    }

    public static void Check(Graphics g, float x, float y, float size, Color color, float strokePx = 2.4f)
    {
        Icon(g, x, y, size, (gg, unit) =>
        {
            using var pen = PenOf(color, strokePx * unit);
            Polyline(gg, pen, 4.8f, 12.6f, 9.8f, 17.6f, 19.4f, 6.6f);
        });
    }

    public static void Refresh(Graphics g, float x, float y, float size, Color color, float strokePx = 1.9f)
    {
        Icon(g, x, y, size, (gg, unit) =>
        {
            using var pen = PenOf(color, strokePx * unit);
            gg.DrawArc(pen, 4.2f, 4.2f, 15.6f, 15.6f, 40f, 290f);
            gg.DrawLine(pen, 18.6f, 8.2f, 15.1f, 7.6f);
            gg.DrawLine(pen, 18.6f, 8.2f, 19.1f, 11.8f);
        });
    }
}
