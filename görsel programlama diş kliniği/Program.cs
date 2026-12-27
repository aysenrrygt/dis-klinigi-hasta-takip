using DisKlinigi.Forms;

namespace DisKlinigi
{
    // Uygulamanın başlangıç noktası: ayarları yükler ve ana formu açar.
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new AnaForm());
        }
    }
}
