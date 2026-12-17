using YMH219Chatbot.Models;
using YMH219Chatbot.Services;

namespace YMH219Chatbot.Forms;

/// <summary>
/// LLM sohbet botu ana penceresi; sağlayıcı/model ayarlarını, asenkron mesajlaşmayı,
/// konuşma bağlamını, hata bildirimlerini ve geçmiş dosya işlemlerini koordine eder.
/// </summary>
public partial class MainForm : Form
{
    private readonly IChatServisi _chatServisi;
    private readonly SohbetGecmisiYoneticisi _gecmisYoneticisi;
    private readonly LlmAyarlari _varsayilanAyarlar;

    private CancellationTokenSource? _aktifIstekCts;
    private bool _ayarYukleniyor;

    /// <summary>
    /// Bağımlılıkları alarak ana formu başlatır.
    /// </summary>
    public MainForm(
        IChatServisi chatServisi,
        SohbetGecmisiYoneticisi gecmisYoneticisi,
        LlmAyarlari varsayilanAyarlar)
    {
        _chatServisi = chatServisi ?? throw new ArgumentNullException(nameof(chatServisi));
        _gecmisYoneticisi = gecmisYoneticisi ?? throw new ArgumentNullException(nameof(gecmisYoneticisi));
        _varsayilanAyarlar = varsayilanAyarlar ?? throw new ArgumentNullException(nameof(varsayilanAyarlar));

        InitializeComponent();
        KontrolleriDoldur();
        HosGeldinMesajiniYaz();
        BaglamSayaciniGuncelle();
    }

    private void KontrolleriDoldur()
    {
        _ayarYukleniyor = true;

        cmbSaglayici.Items.Clear();
        cmbSaglayici.Items.Add(new SaglayiciSecenegi(LlmSaglayiciTuru.Ollama, "Ollama (Yerel - Ücretsiz)"));
        cmbSaglayici.Items.Add(new SaglayiciSecenegi(LlmSaglayiciTuru.OpenAiUyumlu, "OpenAI-Uyumlu API (Bulut)"));
        cmbSaglayici.SelectedIndex = _varsayilanAyarlar.Saglayici == LlmSaglayiciTuru.Ollama ? 0 : 1;

        cmbRol.Items.Clear();
        foreach (RolSablonu rol in RolSablonu.VarsayilanRoller)
        {
            cmbRol.Items.Add(rol);
        }
        cmbRol.SelectedIndex = 0;

        txtApiUrl.Text = _varsayilanAyarlar.ApiUrl;
        txtApiAnahtari.Text = _varsayilanAyarlar.ApiAnahtari;
        txtSistemTalimati.Text = _varsayilanAyarlar.SistemTalimati;

        ModelListesiniDoldur(_varsayilanAyarlar.Saglayici, _varsayilanAyarlar.Model);
        SaglayiciKontrolleriniGuncelle();

        _ayarYukleniyor = false;
    }

    private void ModelListesiniDoldur(LlmSaglayiciTuru saglayici, string? secilecekModel = null)
    {
        IReadOnlyList<string> modeller = saglayici == LlmSaglayiciTuru.Ollama
            ? LlmAyarlari.VarsayilanOllamaModelleri
            : LlmAyarlari.VarsayilanOpenAiModelleri;

        cmbModel.Items.Clear();
        foreach (string model in modeller)
        {
            cmbModel.Items.Add(model);
        }

        string hedefModel = !string.IsNullOrWhiteSpace(secilecekModel) ? secilecekModel : modeller[0];
        if (!cmbModel.Items.Contains(hedefModel))
        {
            cmbModel.Items.Insert(0, hedefModel);
        }

        cmbModel.Text = hedefModel;
    }

    private void SaglayiciKontrolleriniGuncelle()
    {
        LlmSaglayiciTuru saglayici = SeciliSaglayiciyiAl();
        bool bulutMu = saglayici == LlmSaglayiciTuru.OpenAiUyumlu;

        txtApiAnahtari.Enabled = bulutMu;
        lblApiAnahtari.ForeColor = bulutMu
            ? Color.FromArgb(30, 41, 59)
            : Color.FromArgb(148, 163, 184);

        btnModelleriYenile.Text = bulutMu ? "Listele" : "Yenile";
    }

    private LlmSaglayiciTuru SeciliSaglayiciyiAl()
    {
        return cmbSaglayici.SelectedItem is SaglayiciSecenegi secenek
            ? secenek.Tur
            : LlmSaglayiciTuru.Ollama;
    }

    private LlmAyarlari GuncelAyarlariOlustur()
    {
        return new LlmAyarlari
        {
            Saglayici = SeciliSaglayiciyiAl(),
            ApiUrl = txtApiUrl.Text.Trim(),
            Model = cmbModel.Text.Trim(),
            ApiAnahtari = txtApiAnahtari.Text.Trim(),
            SistemTalimati = txtSistemTalimati.Text.Trim(),
            ZamanAsimiSaniye = _varsayilanAyarlar.ZamanAsimiSaniye
        };
    }

    private async Task MesajGonderAkisiniBaslatAsync()
    {
        string girdi = txtMesaj.Text.Trim();
        if (string.IsNullOrEmpty(girdi))
        {
            HataGoster("Lütfen göndermek için bir mesaj yazın.");
            txtMesaj.Focus();
            return;
        }

        if (string.Equals(girdi, "/temizle", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(girdi, "/clear", StringComparison.OrdinalIgnoreCase))
        {
            txtMesaj.Clear();
            SohbetiTemizle(onayIste: false);
            return;
        }

        HatayiGizle();
        LlmAyarlari ayarlar = GuncelAyarlariOlustur();

        IslemDurumunuAyarla(mesgul: true, $"'{ayarlar.Model}' modelinden yanıt bekleniyor...");
        _aktifIstekCts = new CancellationTokenSource();

        try
        {
            // Bağlam korunması için mevcut geçmişle birlikte isteği gönderiyoruz;
            // başarısız olursa geçmiş bozulmaz ve kullanıcının metni giriş kutusunda kalır.
            SohbetYaniti yanit = await _chatServisi.MesajGonderAsync(
                _gecmisYoneticisi.Mesajlar,
                girdi,
                ayarlar,
                _aktifIstekCts.Token);

            var kullaniciMesaji = new SohbetMesaji("user", girdi);
            var asistanMesaji = new SohbetMesaji("assistant", yanit.Icerik, yanit.ModelAdi);

            _gecmisYoneticisi.MesajEkle(kullaniciMesaji);
            _gecmisYoneticisi.MesajEkle(asistanMesaji);

            MesajiEkranaYaz(kullaniciMesaji);
            MesajiEkranaYaz(asistanMesaji);
            BaglamSayaciniGuncelle();

            txtMesaj.Clear();
            txtMesaj.Focus();

            lblDurum.Text = $"Yanıt alındı ({yanit.ModelAdi} • {yanit.SureMs} ms)";
        }
        catch (ChatHatasiException ex)
        {
            HataGoster(ex.Message);
        }
        catch (Exception ex)
        {
            HataGoster($"Beklenmeyen bir hata oluştu: {ex.Message}");
        }
        finally
        {
            _aktifIstekCts?.Dispose();
            _aktifIstekCts = null;
            IslemDurumunuAyarla(mesgul: false, lblDurum.Text ?? "Hazır");
        }
    }

    private async Task ModelleriYenileAsync()
    {
        HatayiGizle();
        LlmAyarlari ayarlar = GuncelAyarlariOlustur();

        IslemDurumunuAyarla(mesgul: true, "Kullanılabilir modeller getiriliyor...");
        _aktifIstekCts = new CancellationTokenSource();

        try
        {
            IReadOnlyList<string> modeller = await _chatServisi.ModelleriGetirAsync(ayarlar, _aktifIstekCts.Token);
            string mevcutModel = cmbModel.Text.Trim();

            cmbModel.Items.Clear();
            foreach (string model in modeller)
            {
                cmbModel.Items.Add(model);
            }

            if (!string.IsNullOrWhiteSpace(mevcutModel) && cmbModel.Items.Contains(mevcutModel))
            {
                cmbModel.Text = mevcutModel;
            }
            else if (cmbModel.Items.Count > 0)
            {
                cmbModel.SelectedIndex = 0;
            }

            lblDurum.Text = $"{modeller.Count} model listelendi.";
        }
        catch (ChatHatasiException ex)
        {
            HataGoster(ex.Message);
        }
        catch (Exception ex)
        {
            HataGoster($"Modeller alınırken beklenmeyen bir hata oluştu: {ex.Message}");
        }
        finally
        {
            _aktifIstekCts?.Dispose();
            _aktifIstekCts = null;
            IslemDurumunuAyarla(mesgul: false, lblDurum.Text ?? "Hazır");
        }
    }

    private void IslemDurumunuAyarla(bool mesgul, string durumMetni)
    {
        btnGonder.Enabled = !mesgul;
        btnIptal.Enabled = mesgul;
        btnModelleriYenile.Enabled = !mesgul;
        cmbSaglayici.Enabled = !mesgul;
        btnKaydet.Enabled = !mesgul;
        btnYukle.Enabled = !mesgul;
        btnGecmisiTemizle.Enabled = !mesgul;
        prgYukleniyor.Visible = mesgul;
        lblDurum.Text = durumMetni;
    }

    private void HataGoster(string mesaj)
    {
        lblHataMesaji.MaximumSize = new Size(Math.Max(300, tblAna.ClientSize.Width - 76), 0);
        lblHataMesaji.Text = $"Hata: {mesaj}";
        pnlHata.Visible = true;
        lblDurum.Text = $"Hata: {mesaj}";
    }

    private void HatayiGizle()
    {
        pnlHata.Visible = false;
        lblHataMesaji.Text = string.Empty;
    }

    private void HosGeldinMesajiniYaz()
    {
        rtbSohbet.Clear();
        BicimliSatirEkle(
            "Sistem",
            Color.FromArgb(71, 85, 105),
            "Sohbet hazır. Sağlayıcı ve rol ayarlarınızı seçip aşağıya mesajınızı yazabilirsiniz.\n" +
            "Not: Önceki mesajlar bağlam olarak modele gönderilir; sıfırlamak için 'Geçmişi Temizle' butonunu veya /temizle komutunu kullanabilirsiniz.");
    }

    private void SohbetEkraniniYenidenCiz()
    {
        rtbSohbet.Clear();
        if (_gecmisYoneticisi.MesajSayisi == 0)
        {
            HosGeldinMesajiniYaz();
            return;
        }

        foreach (SohbetMesaji mesaj in _gecmisYoneticisi.Mesajlar)
        {
            MesajiEkranaYaz(mesaj);
        }
    }

    private void MesajiEkranaYaz(SohbetMesaji mesaj)
    {
        bool kullaniciMi = string.Equals(mesaj.Rol, "user", StringComparison.OrdinalIgnoreCase);
        string baslik = kullaniciMi
            ? $"[{mesaj.ZamanDamgasi:HH:mm:ss}] Sen"
            : string.IsNullOrWhiteSpace(mesaj.ModelAdi)
                ? $"[{mesaj.ZamanDamgasi:HH:mm:ss}] Asistan"
                : $"[{mesaj.ZamanDamgasi:HH:mm:ss}] Asistan ({mesaj.ModelAdi})";

        Color baslikRengi = kullaniciMi
            ? Color.FromArgb(29, 78, 216)
            : Color.FromArgb(5, 150, 105);

        BicimliSatirEkle(baslik, baslikRengi, mesaj.Icerik);
    }

    private void BicimliSatirEkle(string baslik, Color baslikRengi, string icerik)
    {
        if (rtbSohbet.TextLength > 0)
        {
            rtbSohbet.AppendText(Environment.NewLine);
        }

        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionLength = 0;
        rtbSohbet.SelectionFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        rtbSohbet.SelectionColor = baslikRengi;
        rtbSohbet.AppendText(baslik + Environment.NewLine);

        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionLength = 0;
        rtbSohbet.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        rtbSohbet.SelectionColor = Color.FromArgb(15, 23, 42);
        rtbSohbet.AppendText(icerik + Environment.NewLine);

        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.ScrollToCaret();
    }

    private void BaglamSayaciniGuncelle()
    {
        int toplam = _gecmisYoneticisi.MesajSayisi;
        int tur = toplam / 2;
        lblBaglamSayaci.Text = $"Bağlam: {toplam} mesaj ({tur} tur)";
    }

    private void SohbetiTemizle(bool onayIste)
    {
        if (onayIste && _gecmisYoneticisi.MesajSayisi > 0)
        {
            DialogResult karar = MessageBox.Show(
                this,
                "Mevcut konuşma geçmişi ve bağlam temizlensin mi?",
                "Geçmişi Temizle",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (karar != DialogResult.Yes)
            {
                return;
            }
        }

        _gecmisYoneticisi.Temizle();
        HatayiGizle();
        HosGeldinMesajiniYaz();
        BaglamSayaciniGuncelle();
        lblDurum.Text = "Sohbet geçmişi temizlendi.";
    }

    private void CmbSaglayici_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_ayarYukleniyor)
        {
            return;
        }

        LlmSaglayiciTuru saglayici = SeciliSaglayiciyiAl();
        txtApiUrl.Text = saglayici == LlmSaglayiciTuru.Ollama
            ? LlmAyarlari.VarsayilanOllamaUrl
            : LlmAyarlari.VarsayilanOpenAiUrl;

        ModelListesiniDoldur(saglayici);
        SaglayiciKontrolleriniGuncelle();
        HatayiGizle();
    }

    private void CmbRol_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_ayarYukleniyor)
        {
            return;
        }

        if (cmbRol.SelectedItem is RolSablonu rol && !string.IsNullOrEmpty(rol.SistemTalimati))
        {
            txtSistemTalimati.Text = rol.SistemTalimati;
            lblDurum.Text = $"Rol seçildi: {rol.Ad}";
        }
    }

    private async void BtnGonder_Click(object? sender, EventArgs e)
    {
        await MesajGonderAkisiniBaslatAsync();
    }

    private void BtnIptal_Click(object? sender, EventArgs e)
    {
        _aktifIstekCts?.Cancel();
    }

    private async void BtnModelleriYenile_Click(object? sender, EventArgs e)
    {
        await ModelleriYenileAsync();
    }

    private void BtnHataKapat_Click(object? sender, EventArgs e)
    {
        HatayiGizle();
    }

    private void BtnGecmisiTemizle_Click(object? sender, EventArgs e)
    {
        SohbetiTemizle(onayIste: true);
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        if (_gecmisYoneticisi.MesajSayisi == 0)
        {
            HataGoster("Kaydedilecek bir sohbet mesajı bulunmuyor.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Sohbet Geçmişini Kaydet",
            Filter = "JSON Sohbet Dosyası (*.json)|*.json|Metin Dosyası (*.txt)|*.txt",
            DefaultExt = "json",
            FileName = $"sohbet-{DateTime.Now:yyyyMMdd-HHmm}.json"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            if (string.Equals(Path.GetExtension(dialog.FileName), ".txt", StringComparison.OrdinalIgnoreCase))
            {
                _gecmisYoneticisi.MetinOlarakKaydet(dialog.FileName);
            }
            else
            {
                _gecmisYoneticisi.JsonOlarakKaydet(dialog.FileName);
            }

            HatayiGizle();
            lblDurum.Text = $"Sohbet geçmişi kaydedildi: {Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex)
        {
            HataGoster($"Dosya kaydedilirken hata oluştu: {ex.Message}");
        }
    }

    private void BtnYukle_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Sohbet Geçmişi Yükle",
            Filter = "JSON Sohbet Dosyası (*.json)|*.json"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            IReadOnlyList<SohbetMesaji> mesajlar = _gecmisYoneticisi.JsonOlarakYukle(dialog.FileName);
            HatayiGizle();
            SohbetEkraniniYenidenCiz();
            BaglamSayaciniGuncelle();
            lblDurum.Text = $"{mesajlar.Count} mesaj yüklendi ({Path.GetFileName(dialog.FileName)}).";
        }
        catch (ChatHatasiException ex)
        {
            HataGoster(ex.Message);
        }
        catch (Exception ex)
        {
            HataGoster($"Dosya yüklenirken hata oluştu: {ex.Message}");
        }
    }

    private async void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            e.Handled = true;
            if (btnGonder.Enabled)
            {
                await MesajGonderAkisiniBaslatAsync();
            }
        }
    }

    private void MainForm_Resize(object? sender, EventArgs e)
    {
        if (pnlHata.Visible)
        {
            lblHataMesaji.MaximumSize = new Size(Math.Max(300, tblAna.ClientSize.Width - 76), 0);
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _aktifIstekCts?.Cancel();
        _aktifIstekCts?.Dispose();
    }

    private sealed class SaglayiciSecenegi
    {
        public LlmSaglayiciTuru Tur { get; }
        public string GorunenAd { get; }

        public SaglayiciSecenegi(LlmSaglayiciTuru tur, string gorunenAd)
        {
            Tur = tur;
            GorunenAd = gorunenAd;
        }

        public override string ToString() => GorunenAd;
    }
}
