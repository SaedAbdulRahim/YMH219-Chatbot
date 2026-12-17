#nullable enable
namespace YMH219Chatbot.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlUstBaslik = null!;
    private Label lblBaslik = null!;
    private Label lblAltBaslik = null!;

    private TableLayoutPanel tblAna = null!;

    private Panel pnlHata = null!;
    private Panel pnlHataSerit = null!;
    private Label lblHataMesaji = null!;
    private Button btnHataKapat = null!;

    private Panel pnlAyarlar = null!;
    private TableLayoutPanel tblAyarlar = null!;
    private Label lblSaglayici = null!;
    private ComboBox cmbSaglayici = null!;
    private Label lblModel = null!;
    private Panel pnlModelSecim = null!;
    private ComboBox cmbModel = null!;
    private Button btnModelleriYenile = null!;
    private Label lblApiUrl = null!;
    private TextBox txtApiUrl = null!;
    private Label lblRol = null!;
    private ComboBox cmbRol = null!;
    private Label lblApiAnahtari = null!;
    private TextBox txtApiAnahtari = null!;
    private Label lblSistemTalimati = null!;
    private TextBox txtSistemTalimati = null!;

    private Panel pnlAracCubugu = null!;
    private Label lblBaglamSayaci = null!;
    private FlowLayoutPanel flpGecmisButonlar = null!;
    private Button btnKaydet = null!;
    private Button btnYukle = null!;
    private Button btnGecmisiTemizle = null!;

    private Panel pnlSohbetKapsayici = null!;
    private RichTextBox rtbSohbet = null!;

    private Panel pnlGirdiAlani = null!;
    private TableLayoutPanel tblGirdi = null!;
    private TextBox txtMesaj = null!;
    private Panel pnlGonderButonlar = null!;
    private Button btnGonder = null!;
    private Button btnIptal = null!;
    private Label lblKisaYol = null!;

    private StatusStrip stsDurum = null!;
    private ToolStripStatusLabel lblDurum = null!;
    private ToolStripProgressBar prgYukleniyor = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlUstBaslik = new Panel();
        lblAltBaslik = new Label();
        lblBaslik = new Label();

        tblAna = new TableLayoutPanel();

        pnlHata = new Panel();
        pnlHataSerit = new Panel();
        lblHataMesaji = new Label();
        btnHataKapat = new Button();

        pnlAyarlar = new Panel();
        tblAyarlar = new TableLayoutPanel();
        lblSaglayici = new Label();
        cmbSaglayici = new ComboBox();
        lblModel = new Label();
        pnlModelSecim = new Panel();
        cmbModel = new ComboBox();
        btnModelleriYenile = new Button();
        lblApiUrl = new Label();
        txtApiUrl = new TextBox();
        lblRol = new Label();
        cmbRol = new ComboBox();
        lblApiAnahtari = new Label();
        txtApiAnahtari = new TextBox();
        lblSistemTalimati = new Label();
        txtSistemTalimati = new TextBox();

        pnlAracCubugu = new Panel();
        lblBaglamSayaci = new Label();
        flpGecmisButonlar = new FlowLayoutPanel();
        btnKaydet = new Button();
        btnYukle = new Button();
        btnGecmisiTemizle = new Button();

        pnlSohbetKapsayici = new Panel();
        rtbSohbet = new RichTextBox();

        pnlGirdiAlani = new Panel();
        tblGirdi = new TableLayoutPanel();
        txtMesaj = new TextBox();
        pnlGonderButonlar = new Panel();
        btnGonder = new Button();
        btnIptal = new Button();
        lblKisaYol = new Label();

        stsDurum = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        prgYukleniyor = new ToolStripProgressBar();

        pnlUstBaslik.SuspendLayout();
        tblAna.SuspendLayout();
        pnlHata.SuspendLayout();
        pnlAyarlar.SuspendLayout();
        tblAyarlar.SuspendLayout();
        pnlModelSecim.SuspendLayout();
        pnlAracCubugu.SuspendLayout();
        flpGecmisButonlar.SuspendLayout();
        pnlSohbetKapsayici.SuspendLayout();
        pnlGirdiAlani.SuspendLayout();
        tblGirdi.SuspendLayout();
        pnlGonderButonlar.SuspendLayout();
        stsDurum.SuspendLayout();
        SuspendLayout();

        //
        // pnlUstBaslik
        //
        pnlUstBaslik.BackColor = Color.FromArgb(27, 42, 74);
        pnlUstBaslik.Controls.Add(lblAltBaslik);
        pnlUstBaslik.Controls.Add(lblBaslik);
        pnlUstBaslik.Dock = DockStyle.Top;
        pnlUstBaslik.Name = "pnlUstBaslik";
        pnlUstBaslik.Padding = new Padding(18, 12, 18, 12);
        pnlUstBaslik.Size = new Size(1060, 72);

        lblBaslik.AutoSize = true;
        lblBaslik.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        lblBaslik.Location = new Point(18, 10);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Text = "YMH219 — LLM Sohbet Botu (Chatbot)";

        lblAltBaslik.AutoSize = true;
        lblAltBaslik.Font = new Font("Segoe UI", 9.5F);
        lblAltBaslik.ForeColor = Color.FromArgb(203, 213, 225);
        lblAltBaslik.Location = new Point(20, 42);
        lblAltBaslik.Name = "lblAltBaslik";
        lblAltBaslik.Text = "HttpClient • async/await • System.Text.Json • Bağlam Yönetimi ve Servis Kapsülleme";

        //
        // tblAna
        //
        tblAna.BackColor = Color.FromArgb(248, 250, 252);
        tblAna.ColumnCount = 1;
        tblAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblAna.Dock = DockStyle.Fill;
        tblAna.Name = "tblAna";
        tblAna.Padding = new Padding(14, 10, 14, 8);
        tblAna.RowCount = 5;
        tblAna.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblAna.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblAna.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblAna.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        tblAna.Controls.Add(pnlHata, 0, 0);
        tblAna.Controls.Add(pnlAyarlar, 0, 1);
        tblAna.Controls.Add(pnlAracCubugu, 0, 2);
        tblAna.Controls.Add(pnlSohbetKapsayici, 0, 3);
        tblAna.Controls.Add(pnlGirdiAlani, 0, 4);

        //
        // pnlHata (başlangıçta gizli uyarı bandı)
        //
        pnlHata.BackColor = Color.FromArgb(254, 242, 242);
        pnlHata.BorderStyle = BorderStyle.FixedSingle;
        pnlHata.Dock = DockStyle.Top;
        pnlHata.Margin = new Padding(0, 0, 0, 8);
        pnlHata.MinimumSize = new Size(0, 42);
        pnlHata.Name = "pnlHata";
        pnlHata.Padding = new Padding(0, 6, 8, 6);
        pnlHata.AutoSize = true;
        pnlHata.Visible = false;

        pnlHataSerit.BackColor = Color.FromArgb(185, 28, 28);
        pnlHataSerit.Dock = DockStyle.Left;
        pnlHataSerit.Name = "pnlHataSerit";
        pnlHataSerit.Size = new Size(5, 40);

        btnHataKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnHataKapat.BackColor = Color.Transparent;
        btnHataKapat.Cursor = Cursors.Hand;
        btnHataKapat.FlatAppearance.BorderSize = 0;
        btnHataKapat.FlatStyle = FlatStyle.Flat;
        btnHataKapat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnHataKapat.ForeColor = Color.FromArgb(153, 27, 27);
        btnHataKapat.Location = new Point(986, 6);
        btnHataKapat.Name = "btnHataKapat";
        btnHataKapat.Size = new Size(28, 28);
        btnHataKapat.Text = "✕";
        btnHataKapat.Click += BtnHataKapat_Click;

        lblHataMesaji.AutoSize = true;
        lblHataMesaji.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblHataMesaji.ForeColor = Color.FromArgb(153, 27, 27);
        lblHataMesaji.Location = new Point(14, 10);
        lblHataMesaji.MaximumSize = new Size(940, 0);
        lblHataMesaji.Name = "lblHataMesaji";
        lblHataMesaji.Text = string.Empty;

        pnlHata.Controls.Add(lblHataMesaji);
        pnlHata.Controls.Add(btnHataKapat);
        pnlHata.Controls.Add(pnlHataSerit);

        //
        // pnlAyarlar
        //
        pnlAyarlar.AutoSize = true;
        pnlAyarlar.BackColor = Color.FromArgb(241, 245, 249);
        pnlAyarlar.BorderStyle = BorderStyle.FixedSingle;
        pnlAyarlar.Dock = DockStyle.Top;
        pnlAyarlar.Margin = new Padding(0, 0, 0, 8);
        pnlAyarlar.Name = "pnlAyarlar";
        pnlAyarlar.Padding = new Padding(10, 8, 10, 8);

        tblAyarlar.AutoSize = true;
        tblAyarlar.ColumnCount = 6;
        tblAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
        tblAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tblAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tblAyarlar.Dock = DockStyle.Fill;
        tblAyarlar.Name = "tblAyarlar";
        tblAyarlar.RowCount = 3;
        tblAyarlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblAyarlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblAyarlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        lblSaglayici.Anchor = AnchorStyles.Left;
        lblSaglayici.AutoSize = true;
        lblSaglayici.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSaglayici.ForeColor = Color.FromArgb(30, 41, 59);
        lblSaglayici.Margin = new Padding(0, 4, 6, 4);
        lblSaglayici.Name = "lblSaglayici";
        lblSaglayici.Text = "Sağlayıcı:";

        cmbSaglayici.Dock = DockStyle.Fill;
        cmbSaglayici.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSaglayici.Font = new Font("Segoe UI", 9F);
        cmbSaglayici.Margin = new Padding(0, 2, 12, 6);
        cmbSaglayici.Name = "cmbSaglayici";
        cmbSaglayici.SelectedIndexChanged += CmbSaglayici_SelectedIndexChanged;

        lblModel.Anchor = AnchorStyles.Left;
        lblModel.AutoSize = true;
        lblModel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblModel.ForeColor = Color.FromArgb(30, 41, 59);
        lblModel.Margin = new Padding(0, 4, 6, 4);
        lblModel.Name = "lblModel";
        lblModel.Text = "Model:";

        pnlModelSecim.Dock = DockStyle.Fill;
        pnlModelSecim.Height = 28;
        pnlModelSecim.Margin = new Padding(0, 2, 12, 6);
        pnlModelSecim.Name = "pnlModelSecim";

        cmbModel.Dock = DockStyle.Fill;
        cmbModel.DropDownStyle = ComboBoxStyle.DropDown;
        cmbModel.Font = new Font("Segoe UI", 9F);
        cmbModel.Name = "cmbModel";

        btnModelleriYenile.BackColor = Color.White;
        btnModelleriYenile.Cursor = Cursors.Hand;
        btnModelleriYenile.Dock = DockStyle.Right;
        btnModelleriYenile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnModelleriYenile.FlatStyle = FlatStyle.Flat;
        btnModelleriYenile.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnModelleriYenile.ForeColor = Color.FromArgb(30, 41, 59);
        btnModelleriYenile.Name = "btnModelleriYenile";
        btnModelleriYenile.Text = "Yenile";
        btnModelleriYenile.Width = 64;
        btnModelleriYenile.Click += BtnModelleriYenile_Click;

        pnlModelSecim.Controls.Add(cmbModel);
        pnlModelSecim.Controls.Add(btnModelleriYenile);

        lblApiUrl.Anchor = AnchorStyles.Left;
        lblApiUrl.AutoSize = true;
        lblApiUrl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblApiUrl.ForeColor = Color.FromArgb(30, 41, 59);
        lblApiUrl.Margin = new Padding(0, 4, 6, 4);
        lblApiUrl.Name = "lblApiUrl";
        lblApiUrl.Text = "API Adresi:";

        txtApiUrl.Dock = DockStyle.Fill;
        txtApiUrl.Font = new Font("Segoe UI", 9F);
        txtApiUrl.Margin = new Padding(0, 2, 0, 6);
        txtApiUrl.Name = "txtApiUrl";

        lblRol.Anchor = AnchorStyles.Left;
        lblRol.AutoSize = true;
        lblRol.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblRol.ForeColor = Color.FromArgb(30, 41, 59);
        lblRol.Margin = new Padding(0, 4, 6, 4);
        lblRol.Name = "lblRol";
        lblRol.Text = "Bot Rolü:";

        cmbRol.Dock = DockStyle.Fill;
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRol.Font = new Font("Segoe UI", 9F);
        cmbRol.Margin = new Padding(0, 2, 12, 6);
        cmbRol.Name = "cmbRol";
        cmbRol.SelectedIndexChanged += CmbRol_SelectedIndexChanged;

        lblApiAnahtari.Anchor = AnchorStyles.Left;
        lblApiAnahtari.AutoSize = true;
        lblApiAnahtari.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblApiAnahtari.ForeColor = Color.FromArgb(30, 41, 59);
        lblApiAnahtari.Margin = new Padding(0, 4, 6, 4);
        lblApiAnahtari.Name = "lblApiAnahtari";
        lblApiAnahtari.Text = "API Anahtarı:";

        txtApiAnahtari.Dock = DockStyle.Fill;
        txtApiAnahtari.Font = new Font("Segoe UI", 9F);
        txtApiAnahtari.Margin = new Padding(0, 2, 0, 6);
        txtApiAnahtari.Name = "txtApiAnahtari";
        txtApiAnahtari.PlaceholderText = "Yerel Ollama için boş bırakılır (Bulut API için anahtar girin)";
        txtApiAnahtari.UseSystemPasswordChar = true;

        lblSistemTalimati.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSistemTalimati.AutoSize = true;
        lblSistemTalimati.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSistemTalimati.ForeColor = Color.FromArgb(30, 41, 59);
        lblSistemTalimati.Margin = new Padding(0, 6, 6, 0);
        lblSistemTalimati.Name = "lblSistemTalimati";
        lblSistemTalimati.Text = "Sistem Talimatı:";

        txtSistemTalimati.Dock = DockStyle.Fill;
        txtSistemTalimati.Font = new Font("Segoe UI", 9F);
        txtSistemTalimati.Height = 42;
        txtSistemTalimati.Margin = new Padding(0, 2, 0, 0);
        txtSistemTalimati.Multiline = true;
        txtSistemTalimati.Name = "txtSistemTalimati";
        txtSistemTalimati.ScrollBars = ScrollBars.Vertical;

        tblAyarlar.Controls.Add(lblSaglayici, 0, 0);
        tblAyarlar.Controls.Add(cmbSaglayici, 1, 0);
        tblAyarlar.Controls.Add(lblModel, 2, 0);
        tblAyarlar.Controls.Add(pnlModelSecim, 3, 0);
        tblAyarlar.Controls.Add(lblApiUrl, 4, 0);
        tblAyarlar.Controls.Add(txtApiUrl, 5, 0);

        tblAyarlar.Controls.Add(lblRol, 0, 1);
        tblAyarlar.Controls.Add(cmbRol, 1, 1);
        tblAyarlar.Controls.Add(lblApiAnahtari, 2, 1);
        tblAyarlar.Controls.Add(txtApiAnahtari, 3, 1);
        tblAyarlar.SetColumnSpan(txtApiAnahtari, 3);

        tblAyarlar.Controls.Add(lblSistemTalimati, 0, 2);
        tblAyarlar.Controls.Add(txtSistemTalimati, 1, 2);
        tblAyarlar.SetColumnSpan(txtSistemTalimati, 5);

        pnlAyarlar.Controls.Add(tblAyarlar);

        //
        // pnlAracCubugu
        //
        pnlAracCubugu.Dock = DockStyle.Top;
        pnlAracCubugu.Height = 36;
        pnlAracCubugu.Margin = new Padding(0, 0, 0, 6);
        pnlAracCubugu.Name = "pnlAracCubugu";

        lblBaglamSayaci.AutoSize = true;
        lblBaglamSayaci.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBaglamSayaci.ForeColor = Color.FromArgb(51, 65, 85);
        lblBaglamSayaci.Location = new Point(2, 9);
        lblBaglamSayaci.Name = "lblBaglamSayaci";
        lblBaglamSayaci.Text = "Bağlam: 0 mesaj";

        flpGecmisButonlar.AutoSize = true;
        flpGecmisButonlar.Dock = DockStyle.Right;
        flpGecmisButonlar.FlowDirection = FlowDirection.LeftToRight;
        flpGecmisButonlar.Name = "flpGecmisButonlar";
        flpGecmisButonlar.WrapContents = false;

        btnKaydet.BackColor = Color.White;
        btnKaydet.Cursor = Cursors.Hand;
        btnKaydet.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnKaydet.FlatStyle = FlatStyle.Flat;
        btnKaydet.Font = new Font("Segoe UI", 9F);
        btnKaydet.ForeColor = Color.FromArgb(30, 41, 59);
        btnKaydet.Margin = new Padding(0, 2, 6, 2);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(138, 30);
        btnKaydet.Text = "Kaydet (.json/.txt)";
        btnKaydet.Click += BtnKaydet_Click;

        btnYukle.BackColor = Color.White;
        btnYukle.Cursor = Cursors.Hand;
        btnYukle.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnYukle.FlatStyle = FlatStyle.Flat;
        btnYukle.Font = new Font("Segoe UI", 9F);
        btnYukle.ForeColor = Color.FromArgb(30, 41, 59);
        btnYukle.Margin = new Padding(0, 2, 6, 2);
        btnYukle.Name = "btnYukle";
        btnYukle.Size = new Size(108, 30);
        btnYukle.Text = "Yükle (.json)";
        btnYukle.Click += BtnYukle_Click;

        btnGecmisiTemizle.BackColor = Color.FromArgb(254, 242, 242);
        btnGecmisiTemizle.Cursor = Cursors.Hand;
        btnGecmisiTemizle.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
        btnGecmisiTemizle.FlatStyle = FlatStyle.Flat;
        btnGecmisiTemizle.Font = new Font("Segoe UI", 9F);
        btnGecmisiTemizle.ForeColor = Color.FromArgb(153, 27, 27);
        btnGecmisiTemizle.Margin = new Padding(0, 2, 0, 2);
        btnGecmisiTemizle.Name = "btnGecmisiTemizle";
        btnGecmisiTemizle.Size = new Size(132, 30);
        btnGecmisiTemizle.Text = "Geçmişi Temizle";
        btnGecmisiTemizle.Click += BtnGecmisiTemizle_Click;

        flpGecmisButonlar.Controls.Add(btnKaydet);
        flpGecmisButonlar.Controls.Add(btnYukle);
        flpGecmisButonlar.Controls.Add(btnGecmisiTemizle);

        pnlAracCubugu.Controls.Add(lblBaglamSayaci);
        pnlAracCubugu.Controls.Add(flpGecmisButonlar);

        //
        // pnlSohbetKapsayici
        //
        pnlSohbetKapsayici.BackColor = Color.White;
        pnlSohbetKapsayici.BorderStyle = BorderStyle.FixedSingle;
        pnlSohbetKapsayici.Dock = DockStyle.Fill;
        pnlSohbetKapsayici.Margin = new Padding(0, 0, 0, 8);
        pnlSohbetKapsayici.Name = "pnlSohbetKapsayici";
        pnlSohbetKapsayici.Padding = new Padding(6);

        rtbSohbet.BackColor = Color.White;
        rtbSohbet.BorderStyle = BorderStyle.None;
        rtbSohbet.DetectUrls = true;
        rtbSohbet.Dock = DockStyle.Fill;
        rtbSohbet.Font = new Font("Segoe UI", 10F);
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.ScrollBars = RichTextBoxScrollBars.Vertical;

        pnlSohbetKapsayici.Controls.Add(rtbSohbet);

        //
        // pnlGirdiAlani
        //
        pnlGirdiAlani.AutoSize = true;
        pnlGirdiAlani.Dock = DockStyle.Bottom;
        pnlGirdiAlani.Margin = new Padding(0);
        pnlGirdiAlani.Name = "pnlGirdiAlani";

        tblGirdi.AutoSize = true;
        tblGirdi.ColumnCount = 2;
        tblGirdi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblGirdi.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblGirdi.Dock = DockStyle.Top;
        tblGirdi.Name = "tblGirdi";
        tblGirdi.RowCount = 1;
        tblGirdi.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        txtMesaj.AcceptsReturn = true;
        txtMesaj.Dock = DockStyle.Fill;
        txtMesaj.Font = new Font("Segoe UI", 10F);
        txtMesaj.Height = 68;
        txtMesaj.Margin = new Padding(0, 0, 8, 0);
        txtMesaj.Multiline = true;
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajınızı buraya yazın... (Göndermek için Enter, yeni satır için Shift+Enter)";
        txtMesaj.ScrollBars = ScrollBars.Vertical;
        txtMesaj.KeyDown += TxtMesaj_KeyDown;

        pnlGonderButonlar.Height = 68;
        pnlGonderButonlar.Margin = new Padding(0);
        pnlGonderButonlar.Name = "pnlGonderButonlar";
        pnlGonderButonlar.Width = 112;

        btnGonder.BackColor = Color.FromArgb(37, 99, 235);
        btnGonder.Cursor = Cursors.Hand;
        btnGonder.FlatAppearance.BorderSize = 0;
        btnGonder.FlatStyle = FlatStyle.Flat;
        btnGonder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnGonder.ForeColor = Color.White;
        btnGonder.Location = new Point(0, 0);
        btnGonder.Name = "btnGonder";
        btnGonder.Size = new Size(112, 38);
        btnGonder.Text = "Gönder";
        btnGonder.Click += BtnGonder_Click;

        btnIptal.BackColor = Color.FromArgb(226, 232, 240);
        btnIptal.Cursor = Cursors.Hand;
        btnIptal.Enabled = false;
        btnIptal.FlatAppearance.BorderSize = 0;
        btnIptal.FlatStyle = FlatStyle.Flat;
        btnIptal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnIptal.ForeColor = Color.FromArgb(51, 65, 85);
        btnIptal.Location = new Point(0, 42);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(112, 26);
        btnIptal.Text = "İptal";
        btnIptal.Click += BtnIptal_Click;

        pnlGonderButonlar.Controls.Add(btnGonder);
        pnlGonderButonlar.Controls.Add(btnIptal);

        tblGirdi.Controls.Add(txtMesaj, 0, 0);
        tblGirdi.Controls.Add(pnlGonderButonlar, 1, 0);

        lblKisaYol.AutoSize = true;
        lblKisaYol.Dock = DockStyle.Bottom;
        lblKisaYol.Font = new Font("Segoe UI", 8.5F);
        lblKisaYol.ForeColor = Color.FromArgb(100, 116, 139);
        lblKisaYol.Name = "lblKisaYol";
        lblKisaYol.Padding = new Padding(0, 4, 0, 0);
        lblKisaYol.Text = "Enter: Gönder  •  Shift+Enter: Yeni satır  •  /temizle: Sohbet geçmişini sıfırla";

        pnlGirdiAlani.Controls.Add(tblGirdi);
        pnlGirdiAlani.Controls.Add(lblKisaYol);

        //
        // stsDurum
        //
        stsDurum.BackColor = Color.FromArgb(241, 245, 249);
        stsDurum.Items.AddRange([lblDurum, prgYukleniyor]);
        stsDurum.Name = "stsDurum";

        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;

        prgYukleniyor.MarqueeAnimationSpeed = 25;
        prgYukleniyor.Name = "prgYukleniyor";
        prgYukleniyor.Size = new Size(140, 16);
        prgYukleniyor.Style = ProgressBarStyle.Marquee;
        prgYukleniyor.Visible = false;

        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1060, 740);
        Controls.Add(tblAna);
        Controls.Add(pnlUstBaslik);
        Controls.Add(stsDurum);
        MinimumSize = new Size(900, 640);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - LLM Sohbet Botu (Chatbot)";
        Resize += MainForm_Resize;
        FormClosing += MainForm_FormClosing;

        pnlUstBaslik.ResumeLayout(false);
        pnlUstBaslik.PerformLayout();
        tblAna.ResumeLayout(false);
        tblAna.PerformLayout();
        pnlHata.ResumeLayout(false);
        pnlHata.PerformLayout();
        pnlAyarlar.ResumeLayout(false);
        pnlAyarlar.PerformLayout();
        tblAyarlar.ResumeLayout(false);
        tblAyarlar.PerformLayout();
        pnlModelSecim.ResumeLayout(false);
        pnlAracCubugu.ResumeLayout(false);
        pnlAracCubugu.PerformLayout();
        flpGecmisButonlar.ResumeLayout(false);
        pnlSohbetKapsayici.ResumeLayout(false);
        pnlGirdiAlani.ResumeLayout(false);
        pnlGirdiAlani.PerformLayout();
        tblGirdi.ResumeLayout(false);
        tblGirdi.PerformLayout();
        pnlGonderButonlar.ResumeLayout(false);
        stsDurum.ResumeLayout(false);
        stsDurum.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
