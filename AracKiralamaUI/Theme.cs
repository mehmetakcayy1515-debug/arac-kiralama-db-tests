using System.Drawing;

namespace AracKiralamaUI;

/// <summary>Uygulamanın renk ve yazı tipi paleti.</summary>
public static class Theme
{
    public static readonly Color Bg = Color.FromArgb(241, 245, 249);
    public static readonly Color Card = Color.White;
    public static readonly Color Border = Color.FromArgb(226, 232, 240);
    public static readonly Color Text = Color.FromArgb(15, 23, 42);
    public static readonly Color Muted = Color.FromArgb(100, 116, 139);
    public static readonly Color Soft = Color.FromArgb(248, 250, 252);

    public static readonly Color Sidebar = Color.FromArgb(15, 23, 42);
    public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);
    public static readonly Color SidebarText = Color.FromArgb(203, 213, 225);

    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color Success = Color.FromArgb(22, 163, 74);
    public static readonly Color Warning = Color.FromArgb(217, 119, 6);
    public static readonly Color Danger = Color.FromArgb(225, 29, 72);
    public static readonly Color Violet = Color.FromArgb(124, 58, 237);
    public static readonly Color Teal = Color.FromArgb(13, 148, 136);
    public static readonly Color Sky = Color.FromArgb(2, 132, 199);

    public static Font F(float size, FontStyle style = FontStyle.Regular)
        => new("Segoe UI", size, style);

    public static readonly Font H1 = F(17f, FontStyle.Bold);
    public static readonly Font H2 = F(11f, FontStyle.Bold);
    public static readonly Font H3 = F(9.75f, FontStyle.Bold);
    public static readonly Font Body = F(9.5f);
    public static readonly Font Small = F(8.75f);
    public static readonly Font SmallBold = F(8.75f, FontStyle.Bold);
    public static readonly Font Button = F(9f, FontStyle.Bold);
    public static readonly Font Mono = new("Consolas", 9.5f);
}
