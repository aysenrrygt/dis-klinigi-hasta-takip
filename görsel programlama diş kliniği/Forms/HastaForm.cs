using DisKlinigi.Models;
using DisKlinigi.Services;

namespace DisKlinigi.Forms
{
    // Hasta ekleme, güncelleme, silme ve listeleme ekranı.
    // Bu form sadece HastaService'i çağırır; Repository'yi veya SQL'i hiç bilmez.
    public partial class HastaForm : Form
    {
        private HastaService hastaService = new HastaService();
        private int seciliHastaId = 0;   // tablodan seçilen hastanın id'si; seçim yoksa 0
        // Veritabanı hatası bir işlemde yalnızca bir kez gösterilir; aynı işlemin devamındaki hatalar
        // (ör. ardından gelen liste yenileme) yeni kutu açmaz. Yeni işlem başlayınca false yapılır.
        private bool hataGosterildi = false;

        public HastaForm()
        {
            InitializeComponent();
            dgvHastalar.AutoGenerateColumns = false;   // sütunları Designer'da kendimiz tanımladık
            cmbCinsiyet.Items.AddRange(Hasta.Cinsiyetler);   // Kadın / Erkek / Belirtilmemiş
            TemayiUygula();
        }

        // Renkleri Tema sınıfından alıp kontrollere verir.
        private void TemayiUygula()
        {
            BackColor = Tema.Zemin;
            ForeColor = Tema.YaziKoyu;
            pnlGiris.BackColor = Tema.Beyaz;
            lblAra.ForeColor = Tema.YaziSoluk;

            Tema.ButonStil(btnKaydet, Tema.Vurgu, Tema.VurguKoyu);
            Tema.ButonStil(btnGuncelle, Tema.Vurgu, Tema.VurguKoyu);
            Tema.ButonStil(btnSil, Tema.Tehlike, Tema.TehlikeKoyu);
            Tema.ButonStil(btnTemizle, Tema.Ikincil, Tema.IkincilKoyu);
            Tema.TabloStil(dgvHastalar);
        }

        private void HastaForm_Load(object sender, EventArgs e)
        {
            AlanlariTemizle();
            ListeyiYenile();
        }

        // Tabloyu, arama kutusundaki metne göre yeniden doldurur (kutu boşsa tüm hastalar).
        private void ListeyiYenile()
        {
            try
            {
                dgvHastalar.DataSource = hastaService.Ara(txtAra.Text);
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        // Tablo dolunca ilk satır kendiliğinden seçili gelmesin.
        private void dgvHastalar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvHastalar.ClearSelection();
        }

        // Tablodaki bir satıra tıklanınca o hastanın bilgileri kutulara dolar.
        private void dgvHastalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;   // başlık satırına tıklandı
            }

            Hasta? hasta = dgvHastalar.Rows[e.RowIndex].DataBoundItem as Hasta;
            if (hasta == null)
            {
                return;
            }

            seciliHastaId = hasta.Id;
            txtTcKimlikNo.Text = hasta.TcKimlikNo;
            txtAd.Text = hasta.Ad;
            txtSoyad.Text = hasta.Soyad;
            txtTelefon.Text = hasta.Telefon;
            dtpDogumTarihi.Value = hasta.DogumTarihi;
            cmbCinsiyet.SelectedItem = hasta.Cinsiyet;
            txtNotlar.Text = hasta.Notlar;
            ButonlariAyarla();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            hataGosterildi = false;   // yeni işlem: bu işlemdeki ilk veritabanı hatası gösterilsin
            Hasta hasta = FormdanHastaOlustur();
            hasta.Id = 0;   // Kaydet her zaman yeni hasta ekler

            try
            {
                string hata = hastaService.Ekle(hasta);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    HataliAlanaOdaklan();
                    return;
                }

                MessageBox.Show("Hasta kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AlanlariTemizle();
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            hataGosterildi = false;   // yeni işlem: bu işlemdeki ilk veritabanı hatası gösterilsin
            Hasta hasta = FormdanHastaOlustur();

            try
            {
                string hata = hastaService.Guncelle(hasta);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    HataliAlanaOdaklan();
                    SilinmisseListeyiYenile();
                    return;
                }

                MessageBox.Show("Hasta bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AlanlariTemizle();
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            hataGosterildi = false;   // yeni işlem: bu işlemdeki ilk veritabanı hatası gösterilsin
            // Silmeden önce kullanıcıdan onay alınır.
            DialogResult cevap = MessageBox.Show(
                txtAd.Text + " " + txtSoyad.Text + " adlı hastayı silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string hata = hastaService.Sil(seciliHastaId);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SilinmisseListeyiYenile();
                    return;
                }

                MessageBox.Show("Hasta silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AlanlariTemizle();
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();
        }

        // Arama kutusuna her harf yazıldığında liste süzülür.
        // Veritabanına ulaşılamadıysa her harfte yeniden denenmez (her deneme birkaç saniye sürebilir);
        // kutudan çıkıp tekrar girilince yeniden denenir.
        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (hataGosterildi)
            {
                return;
            }
            ListeyiYenile();
        }

        // Arama kutusundayken Enter tuşu Kaydet'i çalıştırmasın.
        private void txtAra_Enter(object sender, EventArgs e)
        {
            AcceptButton = null;
            hataGosterildi = false;   // arama kutusuna her girişte veritabanı yeniden denenebilir
        }

        private void txtAra_Leave(object sender, EventArgs e)
        {
            AcceptButton = btnKaydet;
        }

        // TC ve telefon kutularına sadece rakam yazılabilsin (silme gibi kontrol tuşları serbest).
        private void SadeceRakam_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Yalnızca 0-9 (char.IsDigit Arapça/tam genişlikli rakamları da kabul ettiği için kullanılmaz).
            bool rakam = e.KeyChar >= '0' && e.KeyChar <= '9';
            if (!rakam && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Kutulardaki bilgilerden bir Hasta nesnesi (Model) oluşturur.
        private Hasta FormdanHastaOlustur()
        {
            return new Hasta
            {
                Id = seciliHastaId,
                TcKimlikNo = txtTcKimlikNo.Text.Trim(),
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                DogumTarihi = dtpDogumTarihi.Value.Date,
                Cinsiyet = cmbCinsiyet.SelectedItem as string ?? "",   // seçim yoksa boş; Validator uyarır
                Notlar = txtNotlar.Text.Trim()
            };
        }

        // Validator'ın bildirdiği ilk hatalı alanın kutusuna imleci götürür.
        private void HataliAlanaOdaklan()
        {
            switch (hastaService.HataliAlan)
            {
                case nameof(Hasta.TcKimlikNo): txtTcKimlikNo.Focus(); break;
                case nameof(Hasta.Ad): txtAd.Focus(); break;
                case nameof(Hasta.Soyad): txtSoyad.Focus(); break;
                case nameof(Hasta.Telefon): txtTelefon.Focus(); break;
                case nameof(Hasta.DogumTarihi): dtpDogumTarihi.Focus(); break;
                case nameof(Hasta.Cinsiyet): cmbCinsiyet.Focus(); break;
                case nameof(Hasta.Notlar): txtNotlar.Focus(); break;
            }
        }

        // Kutuları boşaltır, seçimi kaldırır ve imleci ilk kutuya koyar.
        private void AlanlariTemizle()
        {
            seciliHastaId = 0;
            txtTcKimlikNo.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            dtpDogumTarihi.Value = DateTime.Today;
            cmbCinsiyet.SelectedIndex = -1;
            txtNotlar.Clear();
            dgvHastalar.ClearSelection();
            ButonlariAyarla();
            txtTcKimlikNo.Focus();
        }

        // Güncelle ve Sil sadece tablodan bir hasta seçiliyken etkin olur.
        private void ButonlariAyarla()
        {
            bool secimVar = seciliHastaId > 0;
            btnGuncelle.Enabled = secimVar;
            btnSil.Enabled = secimVar;
        }

        // "Kayıt bulunamadı, listeyi yenileyin" uyarısından sonra çağrılır: seçili hasta başka bir yerden
        // silinmişse kutular temizlenir ve liste kendiliğinden yenilenir (ayrı bir yenile düğmesi yoktur).
        private void SilinmisseListeyiYenile()
        {
            if (seciliHastaId > 0 && hastaService.Getir(seciliHastaId) == null)
            {
                AlanlariTemizle();
                ListeyiYenile();
            }
        }

        // Veritabanı kapalıysa veya bağlantı bilgisi yanlışsa program çökmez; bu mesaj gösterilir.
        // Bir işlemde yalnızca ilk hata gösterilir (bkz. hataGosterildi).
        private void VeritabaniHatasiGoster(Exception ex)
        {
            if (hataGosterildi)
            {
                return;
            }
            hataGosterildi = true;
            MessageBox.Show("Veritabanına ulaşılamadı ya da işlem tamamlanamadı.\n\n" +
                "MySQL sunucusunun çalıştığından ve App.config dosyasındaki bağlantı bilgilerinin " +
                "doğru olduğundan emin olun.\n\nAyrıntı: " + ex.Message,
                "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
