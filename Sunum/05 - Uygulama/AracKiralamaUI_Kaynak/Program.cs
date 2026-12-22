using System;
using System.Windows.Forms;

namespace AracKiralamaUI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Sabit piksel yerleşimi kullanıldığından süreç DPI'dan bağımsız çalışır:
        // Windows, %125 gibi ölçeklemelerde pencereyi kendisi büyütür ve tüm yerleşim korunur.
        Application.SetHighDpiMode(HighDpiMode.DpiUnaware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MainForm());
    }
}
