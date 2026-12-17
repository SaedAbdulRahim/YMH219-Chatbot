using YMH219Chatbot.Forms;
using YMH219Chatbot.Models;
using YMH219Chatbot.Services;

namespace YMH219Chatbot;

static class Program
{
    /// <summary>
    /// Uygulamanın ana giriş noktası.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var chatServisi = new ChatServisi();
        var gecmisYoneticisi = new SohbetGecmisiYoneticisi();
        LlmAyarlari varsayilanAyarlar = AyarYukleyici.VarsayilanAyarlariYukle();

        Application.Run(new MainForm(chatServisi, gecmisYoneticisi, varsayilanAyarlar));
    }
}
