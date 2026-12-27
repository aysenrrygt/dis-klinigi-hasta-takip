using DisKlinigi.Models;
using DisKlinigi.Services;

namespace DisKlinigi.Forms
{
    // Hizmet (fiyat listesi) ekleme, güncelleme, silme ve listeleme ekranı.
    // Bu form sadece HizmetService'i çağırır; Repository'yi veya SQL'i hiç bilmez.
    public partial class HizmetForm : Form
    {
        private HizmetService hizmetService = new HizmetService();
        private int seciliHizmetId = 0;      // tablodan seçilen hizmetin id'si; seçim yoksa 0
        // Veritabanı hatası bir işlemde yalnızca bir kez gösterilir; aynı işlemin devamındaki hatalar
        // (ör. ardından gelen liste yenileme) yeni kutu açmaz. Yeni işlem başlayınca false yapılır.
        private bool hataGosterildi = false;
        private bool formYuklendi = false;   // Load çalışana kadar kategori süzgeci listeyi yenilemesin

        public HizmetForm()
        {
            InitializeComponent();
            dgvHizmetler.AutoGenerateColumns = false;   // sütunları Designer'da kendimiz tanımladık
            cmbKategori.Items.AddRange(Hizmet.Kategoriler);   // Muayene / Görüntüleme / ...

            // Süzgeç listesinin başında "Hepsi" vardır; o seçiliyken tüm kategoriler gösterilir.
            cmbKategoriSuz.Items.Add("Hepsi");
            cmbKategoriSuz.Items.AddRange(Hizmet.Kategoriler);
            cmbKategoriSuz.SelectedIndex = 0;
            TemayiUygula();
        }

        // Renkleri Tema sınıfından alıp kontrollere verir.
        private void TemayiUygula()
        {
            BackColor = Tema.Zemin;
            ForeColor = Tema.YaziKoyu;
            pnlGiris.BackColor = Tema.Beyaz;
            lblAra.ForeColor = Tema.YaziSoluk;
            lblKategoriSuz.ForeColor = Tema.YaziSoluk;

            Tema.ButonStil(btnKaydet, Tema.Vurgu, Tema.VurguKoyu);
            Tema.ButonStil(btnGuncelle, Tema.Vurgu, Tema.VurguKoyu);
            Tema.ButonStil(btnSil, Tema.Tehlike, Tema.TehlikeKoyu);
            Tema.ButonStil(btnTemizle, Tema.Ikincil, Tema.IkincilKoyu);
            Tema.TabloStil(dgvHizmetler);
        }

        private void HizmetForm_Load(object sender, EventArgs e)
        {
            formYuklendi = true;
            AlanlariTemizle();
            ListeyiYenile();
        }

        // Tabloyu, arama kutusundaki metne ve seçili kategoriye göre yeniden doldurur.
        private void ListeyiYenile()
        {
            // "Hepsi" (ilk satır) seçiliyse kategoriye göre süzülmez.
            string kategori = cmbKategoriSuz.SelectedIndex <= 0 ? "" : cmbKategoriSuz.Text;

            try
            {
                dgvHizmetler.DataSource = hizmetService.Ara(txtAra.Text, kategori);
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        // Tablo dolunca ilk satır kendiliğinden seçili gelmesin.
        private void dgvHizmetler_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvHizmetler.ClearSelection();
        }

        // Tablodaki bir satıra tıklanınca o hizmetin bilgileri kutulara dolar.
        private void dgvHizmetler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;   // başlık satırına tıklandı
            }

            Hizmet? hizmet = dgvHizmetler.Rows[e.RowIndex].DataBoundItem as Hizmet;
            if (hizmet == null)
            {
                return;
            }

            seciliHizmetId = hizmet.Id;
            txtAd.Text = hizmet.Ad;
            cmbKategori.SelectedItem = hizmet.Kategori;
            // Fiyat binlik ayracı olmadan yazılır (Türkçe Windows'ta 1500,50). Böylece kullanıcı metni
            // değiştirmeden Güncelle'ye basarsa Validator aynı metni kabul eder. Tablodaki sütun biçimli kalır.
            txtFiyat.Text = hizmet.Fiyat.ToString("0.00");
            chkAktif.Checked = hizmet.Aktif;
            ButonlariAyarla();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            hataGosterildi = false;   // yeni işlem: bu işlemdeki ilk veritabanı hatası gösterilsin
            Hizmet hizmet = FormdanHizmetOlustur();
            hizmet.Id = 0;   // Kaydet her zaman yeni hizmet ekler

            try
            {
                string hata = hizmetService.Ekle(hizmet, txtFiyat.Text);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    HataliAlanaOdaklan();
                    return;
                }

                MessageBox.Show("Hizmet kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            Hizmet hizmet = FormdanHizmetOlustur();

            try
            {
                string hata = hizmetService.Guncelle(hizmet, txtFiyat.Text);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    HataliAlanaOdaklan();
                    SilinmisseListeyiYenile();
                    return;
                }

                MessageBox.Show("Hizmet bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                txtAd.Text + " hizmetini silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string hata = hizmetService.Sil(seciliHizmetId);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SilinmisseListeyiYenile();
                    return;
                }

                MessageBox.Show("Hizmet silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // Kategori süzgeci değişince liste süzülür.
        // Kurucuda ilk seçim ("Hepsi") yapılırken form henüz açılmadığı için listeyi Load doldurur.
        private void cmbKategoriSuz_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!formYuklendi)
            {
                return;
            }
            hataGosterildi = false;   // kullanıcı süzgeci değiştirdi: yeni işlem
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

        // Kutulardaki bilgilerden bir Hizmet nesnesi (Model) oluşturur.
        // Fiyat burada yazılmaz: Fiyat kutusundaki metni Service'e ayrıca veririz,
        // Validator metni kontrol edip sayıya çevirir ve hizmet.Fiyat'a yazar.
        private Hizmet FormdanHizmetOlustur()
        {
            return new Hizmet
            {
                Id = seciliHizmetId,
                Ad = txtAd.Text.Trim(),
                Kategori = cmbKategori.SelectedItem as string ?? "",   // seçim yoksa boş; Validator uyarır
                Aktif = chkAktif.Checked
            };
        }

        // Validator'ın bildirdiği ilk hatalı alanın kutusuna imleci götürür.
        private void HataliAlanaOdaklan()
        {
            switch (hizmetService.HataliAlan)
            {
                case nameof(Hizmet.Ad): txtAd.Focus(); break;
                case nameof(Hizmet.Kategori): cmbKategori.Focus(); break;
                case nameof(Hizmet.Fiyat): txtFiyat.Focus(); break;
            }
        }

        // Kutuları boşaltır, seçimi kaldırır ve imleci ilk kutuya koyar.
        private void AlanlariTemizle()
        {
            seciliHizmetId = 0;
            txtAd.Clear();
            cmbKategori.SelectedIndex = -1;
            txtFiyat.Clear();
            chkAktif.Checked = true;
            dgvHizmetler.ClearSelection();
            ButonlariAyarla();
            txtAd.Focus();
        }

        // Güncelle ve Sil sadece tablodan bir hizmet seçiliyken etkin olur.
        private void ButonlariAyarla()
        {
            bool secimVar = seciliHizmetId > 0;
            btnGuncelle.Enabled = secimVar;
            btnSil.Enabled = secimVar;
        }

        // "Kayıt bulunamadı, listeyi yenileyin" uyarısından sonra çağrılır: seçili hizmet başka bir yerden
        // silinmişse kutular temizlenir ve liste kendiliğinden yenilenir (ayrı bir yenile düğmesi yoktur).
        private void SilinmisseListeyiYenile()
        {
            if (seciliHizmetId > 0 && hizmetService.Getir(seciliHizmetId) == null)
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
