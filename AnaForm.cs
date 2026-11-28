using SpeechApp.Models;
using SpeechApp.Services;

namespace SpeechApp;

/// <summary>
/// İki bölümlü ana pencere:
///  - Sol: yazılan metni sesli okur (SesliOkuyucu).
///  - Sağ: mikrofondan konuşmayı yazıya çevirir (KonusmaTanima).
/// Form ses işini kendisi yapmaz; servisleri çağırır, olaylarını dinleyip arayüzü günceller.
/// </summary>
public partial class AnaForm : Form
{
    private readonly SesliOkuyucu _okuyucu = new();
    private readonly KonusmaTanima _tanima = new();

    private static readonly Color AktifRenk = Color.FromArgb(22, 163, 74);   // yeşil
    private static readonly Color BeklemeRenk = Color.FromArgb(217, 119, 6); // turuncu
    private static readonly Color PasifRenk = Color.Gray;

    public AnaForm()
    {
        InitializeComponent();

        _okuyucu.DurumDegisti += (_, durum) => ArayuzdeCalistir(() => OkumaDurumunuGoster(durum));
        _okuyucu.KelimeOkunuyor += (_, kelime) => ArayuzdeCalistir(() => KelimeyiVurgula(kelime.Baslangic, kelime.Uzunluk));

        _tanima.MetinTanindi += (_, sonuc) => ArayuzdeCalistir(() => SonucuEkle(sonuc));
        _tanima.DinlemeDegisti += (_, dinliyor) => ArayuzdeCalistir(() => DinlemeDurumunuGoster(dinliyor));
        _tanima.SesSeviyesiDegisti += (_, seviye) => ArayuzdeCalistir(() => prgMikrofon.Value = Math.Clamp(seviye, 0, 100));
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        SesleriYukle();
        lblDil.Text = $"Tanıma dili: {_tanima.Dil}   (kurulu tanıyıcılar: {string.Join(", ", KonusmaTanima.KuruluDiller())})";
        txtOkunacak.Text = "Hello! This application reads the text you type aloud, " +
                           "and converts your speech into text using the microphone.";
        OkumaDurumunuGoster(OkumaDurumu.Bosta);
        DinlemeDurumunuGoster(false);
    }

    private void SesleriYukle()
    {
        var sesler = _okuyucu.Sesler();
        cmbSes.Items.AddRange(sesler.Cast<object>().ToArray());

        if (sesler.Count == 0)
        {
            lblSesBilgisi.Text = "Kurulu ses bulunamadı";
            btnOku.Enabled = false;
            return;
        }

        cmbSes.SelectedIndex = 0;
    }

    // ---------- Text-to-Speech ----------

    private void btnOku_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtOkunacak.Text))
        {
            MessageBox.Show("Okunacak bir metin yazın.", "Metin boş", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtOkunacak.Focus();
            return;
        }

        try
        {
            _okuyucu.Oku(txtOkunacak.Text);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            MessageBox.Show("Metin okunamadı: " + ex.Message, "Ses hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDuraklat_Click(object? sender, EventArgs e)
    {
        if (_okuyucu.Durum == OkumaDurumu.Okuyor)
            _okuyucu.Duraklat();
        else
            _okuyucu.DevamEt();
    }

    private void btnDurdur_Click(object? sender, EventArgs e) => _okuyucu.Durdur();

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        _okuyucu.Durdur();
        txtOkunacak.Clear();
        txtOkunacak.Focus();
    }

    private void cmbSes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbSes.SelectedItem is not string sesAdi) return;

        // Okuma sürerken ses değiştirilemez; yeni ses bir sonraki okumada kullanılır.
        if (_okuyucu.Durum != OkumaDurumu.Bosta) _okuyucu.Durdur();
        _okuyucu.SesSec(sesAdi);
        lblSesBilgisi.Text = _okuyucu.SesBilgisi(sesAdi);
    }

    private void trkHiz_Scroll(object? sender, EventArgs e)
    {
        _okuyucu.Hiz = trkHiz.Value;
        lblHiz.Text = trkHiz.Value switch
        {
            0 => "0 (normal)",
            < 0 => $"{trkHiz.Value} (yavaş)",
            _ => $"+{trkHiz.Value} (hızlı)"
        };
    }

    /// <summary>Butonları ve durum çubuğunu okuma durumuna göre ayarlar.</summary>
    private void OkumaDurumunuGoster(OkumaDurumu durum)
    {
        bool bosta = durum == OkumaDurumu.Bosta;

        btnOku.Enabled = bosta && cmbSes.Items.Count > 0;
        btnDuraklat.Enabled = !bosta;
        btnDurdur.Enabled = !bosta;
        btnDuraklat.Text = durum == OkumaDurumu.Duraklatildi ? "▶  Devam et" : "⏸  Duraklat";

        // Okunurken metin değiştirilemez; aksi halde vurgulanan kelime yanlış yere düşer.
        txtOkunacak.ReadOnly = !bosta;
        if (bosta) txtOkunacak.Select(0, 0);

        (lblOkumaDurumu.Text, lblOkumaDurumu.ForeColor) = durum switch
        {
            OkumaDurumu.Okuyor => ("● Okuma: okunuyor…", AktifRenk),
            OkumaDurumu.Duraklatildi => ("● Okuma: duraklatıldı", BeklemeRenk),
            _ => ("● Okuma: boşta", PasifRenk)
        };
    }

    /// <summary>O an okunan kelimeyi metin kutusunda seçili gösterir.</summary>
    private void KelimeyiVurgula(int baslangic, int uzunluk)
    {
        if (baslangic + uzunluk <= txtOkunacak.TextLength)
            txtOkunacak.Select(baslangic, uzunluk);
    }

    // ---------- Speech-to-Text ----------

    private void btnDinle_Click(object? sender, EventArgs e)
    {
        if (_tanima.Dinliyor)
        {
            _tanima.Durdur();
            return;
        }

        try
        {
            _tanima.Baslat();
        }
        catch (KonusmaServisiException ex)
        {
            lblDinlemeDurumu.Text = "● Mikrofon: hata";
            lblDinlemeDurumu.ForeColor = Color.Firebrick;
            MessageBox.Show(ex.Message, "Konuşma tanıma başlatılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SonucuEkle(TanimaSonucu sonuc)
    {
        if (txtTaninan.TextLength > 0) txtTaninan.AppendText(" ");
        txtTaninan.AppendText(sonuc.Metin);

        lstSonuclar.Items.Add(sonuc);
        lstSonuclar.TopIndex = lstSonuclar.Items.Count - 1; // en son sonucu görünür yap
        lblBilgi.Text = $"{lstSonuclar.Items.Count} cümle tanındı";
    }

    private void DinlemeDurumunuGoster(bool dinliyor)
    {
        btnDinle.Text = dinliyor ? "■  Dinlemeyi durdur" : "🎤  Dinlemeye başla";
        btnDinle.BackColor = dinliyor ? Color.FromArgb(254, 226, 226) : SystemColors.Control;
        btnDinle.UseVisualStyleBackColor = !dinliyor;
        if (!dinliyor) prgMikrofon.Value = 0;

        lblDinlemeDurumu.Text = dinliyor ? "● Mikrofon: dinleniyor…" : "● Mikrofon: kapalı";
        lblDinlemeDurumu.ForeColor = dinliyor ? Color.Firebrick : PasifRenk;
    }

    private void btnOkumayaAktar_Click(object? sender, EventArgs e)
    {
        if (txtTaninan.TextLength == 0) return;
        _okuyucu.Durdur();
        txtOkunacak.Text = txtTaninan.Text;
    }

    private void btnSonuclariTemizle_Click(object? sender, EventArgs e)
    {
        txtTaninan.Clear();
        lstSonuclar.Items.Clear();
        lblBilgi.Text = "";
    }

    // ---------- Dosya işlemleri ----------

    private void btnMetniAc_Click(object? sender, EventArgs e)
    {
        using var diyalog = new OpenFileDialog { Filter = MetinDosyaServisi.Filtre, Title = "Okunacak metni aç" };
        if (diyalog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _okuyucu.Durdur();
            txtOkunacak.Text = MetinDosyaServisi.MetniOku(diyalog.FileName);
            lblBilgi.Text = "Açıldı: " + Path.GetFileName(diyalog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya okunamadı: " + ex.Message, "Dosya hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnMetniKaydet_Click(object? sender, EventArgs e) =>
        DosyayaKaydet("metin.txt", yol => MetinDosyaServisi.MetniKaydet(yol, txtOkunacak.Text),
            bos: txtOkunacak.TextLength == 0);

    private void btnSonuclariKaydet_Click(object? sender, EventArgs e) =>
        DosyayaKaydet($"tanima-{DateTime.Now:yyyyMMdd-HHmm}.txt",
            yol => MetinDosyaServisi.SonuclariKaydet(yol, lstSonuclar.Items.Cast<TanimaSonucu>()),
            bos: lstSonuclar.Items.Count == 0);

    /// <summary>Kaydetme diyaloğunu açar, seçilen yola <paramref name="yaz"/> ile yazar, hataları yakalar.</summary>
    private void DosyayaKaydet(string varsayilanAd, Action<string> yaz, bool bos)
    {
        if (bos)
        {
            MessageBox.Show("Kaydedilecek bir şey yok.", "Boş", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var diyalog = new SaveFileDialog { Filter = MetinDosyaServisi.Filtre, FileName = varsayilanAd };
        if (diyalog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            yaz(diyalog.FileName);
            lblBilgi.Text = "Kaydedildi: " + Path.GetFileName(diyalog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Dosya hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------- Klavye kısayolları ----------

    /// <summary>
    /// F5 oku, F6 duraklat/devam, Esc okumayı durdur, F8 dinlemeyi aç/kapat.
    /// KeyDown yerine ProcessCmdKey kullanılır: Esc gibi "diyalog tuşları" KeyDown'a ulaşmadan işlenir,
    /// ProcessCmdKey ise odak hangi kontrolde olursa olsun önce forma gelir.
    /// </summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        Button? hedef = keyData switch
        {
            Keys.F5 => btnOku,
            Keys.F6 => btnDuraklat,
            Keys.Escape => btnDurdur,
            Keys.F8 => btnDinle,
            _ => null
        };

        if (hedef is null)
            return base.ProcessCmdKey(ref msg, keyData);

        if (hedef.Enabled) hedef.PerformClick();
        return true;
    }

    // ---------- Yardımcılar ----------

    /// <summary>
    /// Ses servislerinin olayları arka plan iş parçacığından gelebilir;
    /// kontroller yalnızca arayüz iş parçacığında değiştirilebildiği için BeginInvoke ile oraya aktarılır.
    /// </summary>
    private void ArayuzdeCalistir(Action is_)
    {
        if (IsDisposed || !IsHandleCreated) return;
        if (InvokeRequired) BeginInvoke(is_);
        else is_();
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _okuyucu.Dispose();
        _tanima.Dispose();
    }
}
