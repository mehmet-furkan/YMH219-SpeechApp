namespace SpeechApp;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tablo = new TableLayoutPanel();
        grpOku = new GroupBox();
        lblMetin = new Label();
        txtOkunacak = new RichTextBox();
        btnOku = new Button();
        btnDuraklat = new Button();
        btnDurdur = new Button();
        btnTemizle = new Button();
        lblSes = new Label();
        cmbSes = new ComboBox();
        lblSesBilgisi = new Label();
        lblHizBaslik = new Label();
        trkHiz = new TrackBar();
        lblHiz = new Label();
        grpDinle = new GroupBox();
        btnDinle = new Button();
        prgMikrofon = new ProgressBar();
        lblDil = new Label();
        lblTaninan = new Label();
        txtTaninan = new TextBox();
        lblGecmis = new Label();
        lstSonuclar = new ListBox();
        btnOkumayaAktar = new Button();
        btnSonuclariTemizle = new Button();
        btnSonuclariKaydet = new Button();
        btnMetniAc = new Button();
        btnMetniKaydet = new Button();
        durumCubugu = new StatusStrip();
        lblOkumaDurumu = new ToolStripStatusLabel();
        lblDinlemeDurumu = new ToolStripStatusLabel();
        lblBilgi = new ToolStripStatusLabel();
        tablo.SuspendLayout();
        grpOku.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trkHiz).BeginInit();
        grpDinle.SuspendLayout();
        durumCubugu.SuspendLayout();
        SuspendLayout();
        //
        // tablo
        //
        tablo.ColumnCount = 2;
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tablo.Controls.Add(grpOku, 0, 0);
        tablo.Controls.Add(grpDinle, 1, 0);
        tablo.Dock = DockStyle.Fill;
        tablo.Location = new Point(0, 0);
        tablo.Name = "tablo";
        tablo.Padding = new Padding(6);
        tablo.RowCount = 1;
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tablo.Size = new Size(1000, 578);
        tablo.TabIndex = 0;
        //
        // grpOku
        //
        grpOku.Controls.Add(lblMetin);
        grpOku.Controls.Add(txtOkunacak);
        grpOku.Controls.Add(btnOku);
        grpOku.Controls.Add(btnDuraklat);
        grpOku.Controls.Add(btnDurdur);
        grpOku.Controls.Add(btnTemizle);
        grpOku.Controls.Add(lblSes);
        grpOku.Controls.Add(cmbSes);
        grpOku.Controls.Add(lblSesBilgisi);
        grpOku.Controls.Add(lblHizBaslik);
        grpOku.Controls.Add(trkHiz);
        grpOku.Controls.Add(lblHiz);
        grpOku.Controls.Add(btnMetniAc);
        grpOku.Controls.Add(btnMetniKaydet);
        grpOku.Dock = DockStyle.Fill;
        grpOku.Font = new Font("Segoe UI", 9F);
        grpOku.Location = new Point(9, 9);
        grpOku.Name = "grpOku";
        grpOku.Size = new Size(485, 560);
        grpOku.TabIndex = 0;
        grpOku.TabStop = false;
        grpOku.Text = "Metni Sesli Oku (Text-to-Speech)";
        //
        // lblMetin
        //
        lblMetin.AutoSize = true;
        lblMetin.Location = new Point(12, 24);
        lblMetin.Name = "lblMetin";
        lblMetin.Text = "Okunacak metin:";
        //
        // txtOkunacak
        //
        txtOkunacak.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtOkunacak.Font = new Font("Segoe UI", 11F);
        txtOkunacak.HideSelection = false;
        txtOkunacak.Location = new Point(12, 44);
        txtOkunacak.Name = "txtOkunacak";
        txtOkunacak.Size = new Size(461, 336);
        txtOkunacak.TabIndex = 0;
        txtOkunacak.Text = "";
        //
        // btnOku
        //
        btnOku.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOku.Location = new Point(12, 390);
        btnOku.Name = "btnOku";
        btnOku.Size = new Size(105, 34);
        btnOku.TabIndex = 1;
        btnOku.Text = "▶  Oku";
        btnOku.Click += btnOku_Click;
        //
        // btnDuraklat
        //
        btnDuraklat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDuraklat.Location = new Point(123, 390);
        btnDuraklat.Name = "btnDuraklat";
        btnDuraklat.Size = new Size(105, 34);
        btnDuraklat.TabIndex = 2;
        btnDuraklat.Text = "⏸  Duraklat";
        btnDuraklat.Click += btnDuraklat_Click;
        //
        // btnDurdur
        //
        btnDurdur.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDurdur.Location = new Point(234, 390);
        btnDurdur.Name = "btnDurdur";
        btnDurdur.Size = new Size(105, 34);
        btnDurdur.TabIndex = 3;
        btnDurdur.Text = "■  Durdur";
        btnDurdur.Click += btnDurdur_Click;
        //
        // btnTemizle
        //
        btnTemizle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnTemizle.Location = new Point(345, 390);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(105, 34);
        btnTemizle.TabIndex = 4;
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += btnTemizle_Click;
        //
        // lblSes
        //
        lblSes.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblSes.AutoSize = true;
        lblSes.Location = new Point(12, 440);
        lblSes.Name = "lblSes";
        lblSes.Text = "Ses:";
        //
        // cmbSes
        //
        cmbSes.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        cmbSes.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSes.Location = new Point(56, 436);
        cmbSes.Name = "cmbSes";
        cmbSes.Size = new Size(230, 23);
        cmbSes.TabIndex = 5;
        cmbSes.SelectedIndexChanged += cmbSes_SelectedIndexChanged;
        //
        // lblSesBilgisi
        //
        lblSesBilgisi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblSesBilgisi.AutoSize = true;
        lblSesBilgisi.ForeColor = Color.DimGray;
        lblSesBilgisi.Location = new Point(296, 440);
        lblSesBilgisi.Name = "lblSesBilgisi";
        lblSesBilgisi.Text = "";
        //
        // lblHizBaslik
        //
        lblHizBaslik.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblHizBaslik.AutoSize = true;
        lblHizBaslik.Location = new Point(12, 480);
        lblHizBaslik.Name = "lblHizBaslik";
        lblHizBaslik.Text = "Hız:";
        //
        // trkHiz
        //
        trkHiz.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        trkHiz.AutoSize = false;
        trkHiz.LargeChange = 2;
        trkHiz.Location = new Point(50, 474);
        trkHiz.Maximum = 10;
        trkHiz.Minimum = -10;
        trkHiz.Name = "trkHiz";
        trkHiz.Size = new Size(240, 32);
        trkHiz.TabIndex = 6;
        trkHiz.TickFrequency = 2;
        trkHiz.Scroll += trkHiz_Scroll;
        //
        // lblHiz
        //
        lblHiz.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblHiz.AutoSize = true;
        lblHiz.Location = new Point(296, 480);
        lblHiz.Name = "lblHiz";
        lblHiz.Text = "0 (normal)";
        //
        // btnMetniAc
        //
        btnMetniAc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnMetniAc.Location = new Point(12, 518);
        btnMetniAc.Name = "btnMetniAc";
        btnMetniAc.Size = new Size(140, 30);
        btnMetniAc.TabIndex = 7;
        btnMetniAc.Text = "Dosyadan aç…";
        btnMetniAc.Click += btnMetniAc_Click;
        //
        // btnMetniKaydet
        //
        btnMetniKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnMetniKaydet.Location = new Point(158, 518);
        btnMetniKaydet.Name = "btnMetniKaydet";
        btnMetniKaydet.Size = new Size(140, 30);
        btnMetniKaydet.TabIndex = 8;
        btnMetniKaydet.Text = ".txt olarak kaydet…";
        btnMetniKaydet.Click += btnMetniKaydet_Click;
        //
        // grpDinle
        //
        grpDinle.Controls.Add(btnDinle);
        grpDinle.Controls.Add(prgMikrofon);
        grpDinle.Controls.Add(lblDil);
        grpDinle.Controls.Add(lblTaninan);
        grpDinle.Controls.Add(txtTaninan);
        grpDinle.Controls.Add(lblGecmis);
        grpDinle.Controls.Add(lstSonuclar);
        grpDinle.Controls.Add(btnOkumayaAktar);
        grpDinle.Controls.Add(btnSonuclariTemizle);
        grpDinle.Controls.Add(btnSonuclariKaydet);
        grpDinle.Dock = DockStyle.Fill;
        grpDinle.Font = new Font("Segoe UI", 9F);
        grpDinle.Location = new Point(500, 9);
        grpDinle.Name = "grpDinle";
        grpDinle.Size = new Size(491, 560);
        grpDinle.TabIndex = 1;
        grpDinle.TabStop = false;
        grpDinle.Text = "Konuşmayı Yazıya Çevir (Speech-to-Text)";
        //
        // btnDinle
        //
        btnDinle.Location = new Point(12, 24);
        btnDinle.Name = "btnDinle";
        btnDinle.Size = new Size(190, 38);
        btnDinle.TabIndex = 0;
        btnDinle.Text = "🎤  Dinlemeye başla";
        btnDinle.Click += btnDinle_Click;
        //
        // prgMikrofon
        //
        prgMikrofon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        prgMikrofon.Location = new Point(214, 33);
        prgMikrofon.Name = "prgMikrofon";
        prgMikrofon.Size = new Size(265, 20);
        prgMikrofon.TabIndex = 1;
        //
        // lblDil
        //
        lblDil.AutoSize = true;
        lblDil.ForeColor = Color.DimGray;
        lblDil.Location = new Point(12, 70);
        lblDil.Name = "lblDil";
        lblDil.Text = "Tanıma dili:";
        //
        // lblTaninan
        //
        lblTaninan.AutoSize = true;
        lblTaninan.Location = new Point(12, 96);
        lblTaninan.Name = "lblTaninan";
        lblTaninan.Text = "Tanınan metin:";
        //
        // txtTaninan
        //
        txtTaninan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTaninan.Font = new Font("Segoe UI", 11F);
        txtTaninan.Location = new Point(12, 116);
        txtTaninan.Multiline = true;
        txtTaninan.Name = "txtTaninan";
        txtTaninan.ReadOnly = true;
        txtTaninan.ScrollBars = ScrollBars.Vertical;
        txtTaninan.Size = new Size(467, 110);
        txtTaninan.TabIndex = 2;
        //
        // lblGecmis
        //
        lblGecmis.AutoSize = true;
        lblGecmis.Location = new Point(12, 236);
        lblGecmis.Name = "lblGecmis";
        lblGecmis.Text = "Zaman damgalı sonuçlar (saat, metin, güven oranı):";
        //
        // lstSonuclar
        //
        lstSonuclar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstSonuclar.HorizontalScrollbar = true;
        lstSonuclar.IntegralHeight = false;
        lstSonuclar.Location = new Point(12, 256);
        lstSonuclar.Name = "lstSonuclar";
        lstSonuclar.Size = new Size(467, 124);
        lstSonuclar.TabIndex = 3;
        //
        // btnOkumayaAktar
        //
        btnOkumayaAktar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOkumayaAktar.Location = new Point(12, 390);
        btnOkumayaAktar.Name = "btnOkumayaAktar";
        btnOkumayaAktar.Size = new Size(190, 34);
        btnOkumayaAktar.TabIndex = 4;
        btnOkumayaAktar.Text = "◀  Okuma alanına aktar";
        btnOkumayaAktar.Click += btnOkumayaAktar_Click;
        //
        // btnSonuclariTemizle
        //
        btnSonuclariTemizle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSonuclariTemizle.Location = new Point(208, 390);
        btnSonuclariTemizle.Name = "btnSonuclariTemizle";
        btnSonuclariTemizle.Size = new Size(105, 34);
        btnSonuclariTemizle.TabIndex = 5;
        btnSonuclariTemizle.Text = "Temizle";
        btnSonuclariTemizle.Click += btnSonuclariTemizle_Click;
        //
        // btnSonuclariKaydet
        //
        btnSonuclariKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSonuclariKaydet.Location = new Point(319, 390);
        btnSonuclariKaydet.Name = "btnSonuclariKaydet";
        btnSonuclariKaydet.Size = new Size(140, 34);
        btnSonuclariKaydet.TabIndex = 6;
        btnSonuclariKaydet.Text = ".txt olarak kaydet…";
        btnSonuclariKaydet.Click += btnSonuclariKaydet_Click;
        //
        // durumCubugu
        //
        durumCubugu.Items.AddRange(new ToolStripItem[] { lblOkumaDurumu, lblDinlemeDurumu, lblBilgi });
        durumCubugu.Location = new Point(0, 578);
        durumCubugu.Name = "durumCubugu";
        durumCubugu.Size = new Size(1000, 22);
        durumCubugu.TabIndex = 1;
        //
        // lblOkumaDurumu
        //
        lblOkumaDurumu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblOkumaDurumu.Name = "lblOkumaDurumu";
        lblOkumaDurumu.Text = "● Okuma: boşta";
        //
        // lblDinlemeDurumu
        //
        lblDinlemeDurumu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDinlemeDurumu.Margin = new Padding(20, 3, 0, 2);
        lblDinlemeDurumu.Name = "lblDinlemeDurumu";
        lblDinlemeDurumu.Text = "● Mikrofon: kapalı";
        //
        // lblBilgi
        //
        lblBilgi.ForeColor = Color.DimGray;
        lblBilgi.Margin = new Padding(20, 3, 0, 2);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Spring = true;
        lblBilgi.TextAlign = ContentAlignment.MiddleRight;
        lblBilgi.Text = "";
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 600);
        Controls.Add(tablo);
        Controls.Add(durumCubugu);
        MinimumSize = new Size(900, 560);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Speech App — YMH219";
        Load += AnaForm_Load;
        FormClosing += AnaForm_FormClosing;
        tablo.ResumeLayout(false);
        grpOku.ResumeLayout(false);
        grpOku.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trkHiz).EndInit();
        grpDinle.ResumeLayout(false);
        grpDinle.PerformLayout();
        durumCubugu.ResumeLayout(false);
        durumCubugu.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tablo;
    private GroupBox grpOku;
    private Label lblMetin;
    private RichTextBox txtOkunacak;
    private Button btnOku;
    private Button btnDuraklat;
    private Button btnDurdur;
    private Button btnTemizle;
    private Label lblSes;
    private ComboBox cmbSes;
    private Label lblSesBilgisi;
    private Label lblHizBaslik;
    private TrackBar trkHiz;
    private Label lblHiz;
    private GroupBox grpDinle;
    private Button btnDinle;
    private ProgressBar prgMikrofon;
    private Label lblDil;
    private Label lblTaninan;
    private TextBox txtTaninan;
    private Label lblGecmis;
    private ListBox lstSonuclar;
    private Button btnOkumayaAktar;
    private Button btnSonuclariTemizle;
    private Button btnSonuclariKaydet;
    private Button btnMetniAc;
    private Button btnMetniKaydet;
    private StatusStrip durumCubugu;
    private ToolStripStatusLabel lblOkumaDurumu;
    private ToolStripStatusLabel lblDinlemeDurumu;
    private ToolStripStatusLabel lblBilgi;
}
