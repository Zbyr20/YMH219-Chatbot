namespace Chatbot
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın giriş noktası. Windows Forms uygulamaları tek bir "UI thread" üzerinde çalışır;
        /// [STAThread] bu thread'in Windows bileşenleriyle (pano, dosya diyaloğu vb.) uyumlu olmasını sağlar.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Yüksek DPI, varsayılan yazı tipi gibi WinForms ayarlarını uygular.
            ApplicationConfiguration.Initialize();
            Application.Run(new AnaForm());
        }
    }
}
