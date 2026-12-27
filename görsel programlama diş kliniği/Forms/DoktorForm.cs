using DisKlinigi.Models;
using DisKlinigi.Services;

namespace DisKlinigi.Forms
{
    // Doktor ekleme, güncelleme, silme ve listeleme ekranı.
    // Bu form sadece DoktorService'i çağırır; Repository'yi veya SQL'i hiç bilmez.
    public partial class DoktorForm : Form
    {
        private DoktorService doktorService = new DoktorService();
        private BransService bransService = new BransService();
        private int seciliDoktorId = 0;   // tablodan seçilen doktorun id'si; seçim yoksa 0
        // Veritabanı hatası bir işlemde yalnızca bir kez gösterilir; aynı işlemin devamındaki hatalar
        // (ör. ardından gelen liste yenileme) yeni kutu açmaz. Yeni işlem başlayınca false yapılır.
        private bool hataGosterildi = false;

        public DoktorForm()
        {
            InitializeComponent();
            dgvDoktorlar.AutoGenerateColumns = false;   // sütunları Designer'da kendimiz tanımladık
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
            Tema.TabloStil(dgvDoktorlar);
        }

        private void DoktorForm_Load(object sender, EventArgs e)
        {
            BranslariDoldur();
            AlanlariTemizle();
            ListeyiYenile();
        }

        // Branş ComboBox'ını doldurur. Branşlar SQL dosyasından gelir, bu ekrandan eklenmez.
        // DisplayMember: listede görünen yazı, ValueMember: seçilince alınan değer (Id).
        private void BranslariDoldur()
        {
            try
            {
                cmbBrans.DisplayMember = nameof(Brans.Ad);
                cmbBrans.ValueMember = nameof(Brans.Id);
                cmbBrans.DataSource = bransService.Listele();
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        // Tabloyu, arama kutusundaki metne göre yeniden doldurur (kutu boşsa tüm doktorlar).
        private void ListeyiYenile()
        {
            try
            {
                dgvDoktorlar.DataSource = doktorService.Ara(txtAra.Text);
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        // Tablo dolunca ilk satır kendiliğinden seçili gelmesin.
        private void dgvDoktorlar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvDoktorlar.ClearSelection();
        }

        // Tablodaki bir satıra tıklanınca o doktorun bilgileri kutulara dolar.
        private void dgvDoktorlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;   // başlık satırına tıklandı
            }

            Doktor? doktor = dgvDoktorlar.Rows[e.RowIndex].DataBoundItem as Doktor;
            if (doktor == null)
            {
                return;
            }

            seciliDoktorId = doktor.Id;
            txtAd.Text = doktor.Ad;
            txtSoyad.Text = doktor.Soyad;
            cmbBrans.SelectedValue = doktor.BransId;
            txtTelefon.Text = doktor.Telefon;
            ButonlariAyarla();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            hataGosterildi = false;   // yeni işlem: bu işlemdeki ilk veritabanı hatası gösterilsin
            Doktor doktor = FormdanDoktorOlustur();
            doktor.Id = 0;   // Kaydet her zaman yeni doktor ekler

            try
            {
                string hata = doktorService.Ekle(doktor);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    HataliAlanaOdaklan();
                    return;
                }

                MessageBox.Show("Doktor kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            Doktor doktor = FormdanDoktorOlustur();

            try
            {
                string hata = doktorService.Guncelle(doktor);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    HataliAlanaOdaklan();
                    SilinmisseListeyiYenile();
                    return;
                }

                MessageBox.Show("Doktor bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                txtAd.Text + " " + txtSoyad.Text + " adlı doktoru silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string hata = doktorService.Sil(seciliDoktorId);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SilinmisseListeyiYenile();
                    return;
                }

                MessageBox.Show("Doktor silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // Telefon kutusuna sadece rakam yazılabilsin (silme gibi kontrol tuşları serbest).
        private void SadeceRakam_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Yalnızca 0-9 (char.IsDigit Arapça/tam genişlikli rakamları da kabul ettiği için kullanılmaz).
            bool rakam = e.KeyChar >= '0' && e.KeyChar <= '9';
            if (!rakam && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Kutulardaki bilgilerden bir Doktor nesnesi (Model) oluşturur.
        // Branş seçilmemişse SelectedValue null olur; Convert.ToInt32(null) 0 verir ve Validator uyarır.
        private Doktor FormdanDoktorOlustur()
        {
            return new Doktor
            {
                Id = seciliDoktorId,
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                BransId = Convert.ToInt32(cmbBrans.SelectedValue),
                Telefon = txtTelefon.Text.Trim()
            };
        }

        // Validator'ın bildirdiği ilk hatalı alanın kutusuna imleci götürür.
        private void HataliAlanaOdaklan()
        {
            switch (doktorService.HataliAlan)
            {
                case nameof(Doktor.Ad): txtAd.Focus(); break;
                case nameof(Doktor.Soyad): txtSoyad.Focus(); break;
                case nameof(Doktor.BransId): cmbBrans.Focus(); break;
                case nameof(Doktor.Telefon): txtTelefon.Focus(); break;
            }
        }

        // Kutuları boşaltır, seçimi kaldırır ve imleci ilk kutuya koyar.
        private void AlanlariTemizle()
        {
            seciliDoktorId = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            cmbBrans.SelectedIndex = -1;
            txtTelefon.Clear();
            dgvDoktorlar.ClearSelection();
            ButonlariAyarla();
            txtAd.Focus();
        }

        // Güncelle ve Sil sadece tablodan bir doktor seçiliyken etkin olur.
        private void ButonlariAyarla()
        {
            bool secimVar = seciliDoktorId > 0;
            btnGuncelle.Enabled = secimVar;
            btnSil.Enabled = secimVar;
        }

        // "Kayıt bulunamadı, listeyi yenileyin" uyarısından sonra çağrılır: seçili doktor başka bir yerden
        // silinmişse kutular temizlenir ve liste kendiliğinden yenilenir (ayrı bir yenile düğmesi yoktur).
        private void SilinmisseListeyiYenile()
        {
            if (seciliDoktorId > 0 && doktorService.Getir(seciliDoktorId) == null)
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
