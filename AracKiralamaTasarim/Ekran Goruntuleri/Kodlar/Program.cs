using System.Drawing.Imaging;
using System.Globalization;

namespace AracKiralamaTasarim;

/// <summary>
/// Giriş noktası.
///   AracKiralamaTasarim.exe                          → canlı, etkileşimli uygulamayı açar (AracKiralamaUI)
///   AracKiralamaTasarim.exe --tasarim                → poster önizleme penceresini açar
///   AracKiralamaTasarim.exe --export dosya.png       → PNG üretir (varsayılan 3840×2160)
///   AracKiralamaTasarim.exe --export dosya.png --scale 2
/// </summary>
internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        string exportPath = null;
        float scale = 2f;
        bool help = false;
        bool posterPreview = false;

        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i];
            if (a.Equals("--export", StringComparison.OrdinalIgnoreCase) || a.Equals("-e", StringComparison.OrdinalIgnoreCase))
            {
                if (i + 1 < args.Length) exportPath = args[++i];
            }
            else if (a.Equals("--scale", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                if (float.TryParse(args[++i], NumberStyles.Float, CultureInfo.InvariantCulture, out float s))
                    scale = Math.Clamp(s, 0.5f, 4f);
            }
            else if (a.Equals("--tasarim", StringComparison.OrdinalIgnoreCase) ||
                     a.Equals("--poster", StringComparison.OrdinalIgnoreCase) ||
                     a.Equals("--onizleme", StringComparison.OrdinalIgnoreCase))
            {
                posterPreview = true;
            }
            else if (a is "--help" or "-h" or "/?")
            {
                help = true;
            }
            else if (exportPath == null && a.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            {
                exportPath = a;
            }
        }

        if (exportPath != null)
        {
            try
            {
                var data = PosterData.Load();
                using var bmp = PosterRenderer.Render(data, scale);
                string full = Path.GetFullPath(exportPath);
                string dir = Path.GetDirectoryName(full);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                bmp.Save(full, ImageFormat.Png);
                return 0;
            }
            catch (Exception ex)
            {
                try
                {
                    File.WriteAllText(Path.ChangeExtension(Path.GetFullPath(exportPath), ".hata.txt"),
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + Environment.NewLine + ex);
                }
                catch { /* yoksay */ }
                return 1;
            }
        }

        Application.SetHighDpiMode(HighDpiMode.DpiUnaware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        if (help)
        {
            MessageBox.Show(
                "Kullanım:\n\n" +
                "  AracKiralamaTasarim.exe                         → canlı uygulamayı aç (tüm sayfalar aktif)\n" +
                "  AracKiralamaTasarim.exe --tasarim               → poster önizleme penceresi\n" +
                "  AracKiralamaTasarim.exe --export dosya.png      → 3840×2160 PNG üretir\n" +
                "  AracKiralamaTasarim.exe --export dosya.png --scale 2\n\n" +
                "Veri kaynağı: canlı AracKiralama14DB (ARAC_CONNSTR ile değiştirilebilir);\n" +
                "poster veritabanına ulaşamazsa gömülü anlık görüntüyü kullanır.",
                "AracKiralama — C# WinForms (GDI+)",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return 0;
        }

        if (posterPreview)
        {
            Application.Run(new TasarimForm());
        }
        else
        {
            // Varsayılan: resim değil, gerçek ve etkileşimli uygulama (9 sayfa, canlı veritabanı)
            Application.Run(new AracKiralamaUI.MainForm());
        }
        return 0;
    }
}
