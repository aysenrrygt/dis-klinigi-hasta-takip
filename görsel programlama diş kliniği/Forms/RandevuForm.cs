using DisKlinigi.Models;
using DisKlinigi.Services;

namespace DisKlinigi.Forms
{
    // Randevu ekleme, güncelleme, silme ve listeleme ekranı.
    // Hasta, branş, doktor ve durum ComboBox'larla seçilir. Form sadece Service sınıflarını çağırır; SQL'i hiç bilmez.
    // Alttaki "Randevunun Hizmetleri" bölümünde seçili randevuya fiyat listesinden hizmet eklenir/çıkarılır.
    public partial class RandevuForm : Form
    {
        private RandevuService randevuService = new RandevuService();
        private HastaService hastaService = new HastaService();
        private DoktorService doktorService = new DoktorService();
        private BransService bransService = new BransService();
        private HizmetService hizmetService = new HizmetService();
        private RandevuHizmetService randevuHizmetService = new RandevuHizmetService();
        private int seciliRandevuId = 0;   // tablodan seçilen randevunun id'si; seçim yoksa 0
        // Veritabanı hatası bir işlemde yalnızca bir kez gösterilir; aynı işlemin devamındaki hatalar
        // (ör. ardından gelen liste yenileme) yeni kutu açmaz. Yeni işlem başlayınca false yapılır.
        private bool hataGosterildi = false;

        public RandevuForm()
        {
            InitializeComponent();
            dgvRandevular.AutoGenerateColumns = false;   // sütunları Designer'da kendimiz tanımladık
            dgvRandevuHizmetleri.AutoGenerateColumns = false;
            cmbDurum.Items.AddRange(Randevu.Durumlar);   // Bekliyor / Tamamlandı / İptal
            TemayiUygula();
        }

        // Renkleri Tema sınıfından alıp kontrollere verir.
        private void TemayiUygula()
        {
            BackColor = Tema.Zemin;
            ForeColor = Tema.YaziKoyu;
            pnlGiris.BackColor = Tema.Beyaz;
            txtHastaNotlari.BackColor = Tema.Zemin;   // salt okunur kutu, yazılabilen kutulardan ayrı görünsün
            lblAra.ForeColor = Tema.YaziSoluk;

            Tema.ButonStil(btnKaydet, Tema.Vurgu, Tema.VurguKoyu);
            Tema.ButonStil(btnGuncelle, Tema.Vurgu, Tema.VurguKoyu);
            Tema.ButonStil(btnSil, Tema.Tehlike, Tema.TehlikeKoyu);
            Tema.ButonStil(btnTemizle, Tema.Ikincil, Tema.IkincilKoyu);
            Tema.TabloStil(dgvRandevular);

            Tema.ButonStil(btnHizmetEkle, Tema.Vurgu, Tema.VurguKoyu);
            Tema.ButonStil(btnHizmetCikar, Tema.Tehlike, Tema.TehlikeKoyu);
            Tema.TabloStil(dgvRandevuHizmetleri);
        }

        private void RandevuForm_Load(object sender, EventArgs e)
        {
            AcilirListeleriDoldur();
            AlanlariTemizle();
            ListeyiYenile();
        }

        // Hasta, branş ve hizmet ComboBox'larını doldurur; doktor listesi branş seçilince dolar.
        // DisplayMember: listede görünen yazı, ValueMember: seçilince alınan değer (Id).
        private void AcilirListeleriDoldur()
        {
            try
            {
                cmbHasta.DisplayMember = nameof(Hasta.AdSoyad);
                cmbHasta.ValueMember = nameof(Hasta.Id);
                cmbHasta.DataSource = hastaService.Listele();

                cmbDoktor.DisplayMember = nameof(Doktor.AdSoyadBrans);
                cmbDoktor.ValueMember = nameof(Doktor.Id);

                // Listenin başına "Hepsi" eklenir; Id'si 0 olduğu için tüm doktorlar gösterilir.
                List<Brans> branslar = bransService.Listele();
                branslar.Insert(0, new Brans { Id = 0, Ad = "Hepsi" });
                cmbBrans.DisplayMember = nameof(Brans.Ad);
                cmbBrans.ValueMember = nameof(Brans.Id);
                cmbBrans.DataSource = branslar;   // bu satır cmbBrans_SelectedIndexChanged'i de çalıştırır

                // Hizmet listesinde sadece aktif hizmetler, "Ad (Fiyat TL)" biçiminde görünür.
                // Liste form açılırken bir kez dolar; fiyat listesi değişirse Randevular ekranı yeniden açılınca güncellenir.
                cmbHizmet.DisplayMember = nameof(Hizmet.AdFiyat);
                cmbHizmet.ValueMember = nameof(Hizmet.Id);
                cmbHizmet.DataSource = hizmetService.AktifleriListele();
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        // Branş değişince doktor listesi sadece o branşın doktorlarıyla yeniden doldurulur.
        private void cmbBrans_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Branşı kullanıcı kendisi değiştirdiyse (kutu odaktaysa) yeni işlem başlar, hata yeniden gösterilebilir.
            // Tablo tıklaması veya Temizle sırasında koddan yapılan değişiklikte kutu odakta değildir.
            if (cmbBrans.Focused)
            {
                hataGosterildi = false;
            }

            try
            {
                int bransId = Convert.ToInt32(cmbBrans.SelectedValue);   // "Hepsi" için 0
                cmbDoktor.DataSource = doktorService.BransaGoreListele(bransId);
                cmbDoktor.SelectedIndex = -1;   // yeni listede doktor kendiliğinden seçili gelmesin
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        // Hasta seçilince hastanın notları (alerji, hastalık, ilaç) salt okunur kutuda gösterilir.
        // Notlar hasta listesiyle birlikte geldiği için veritabanına tekrar gidilmez.
        private void cmbHasta_SelectedIndexChanged(object sender, EventArgs e)
        {
            Hasta? hasta = cmbHasta.SelectedItem as Hasta;
            txtHastaNotlari.Text = hasta == null ? "" : hasta.Notlar;
        }

        // Tabloyu, arama kutusundaki metne göre yeniden doldurur (kutu boşsa tüm randevular).
        private void ListeyiYenile()
        {
            try
            {
                dgvRandevular.DataSource = randevuService.Ara(txtAra.Text);
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        // Tablo dolunca ilk satır kendiliğinden seçili gelmesin.
        private void dgvRandevular_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvRandevular.ClearSelection();
        }

        // Tablodaki bir satıra tıklanınca o randevunun bilgileri kutulara dolar.
        private void dgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            hataGosterildi = false;   // yeni işlem: bu işlemdeki ilk veritabanı hatası gösterilsin
            if (e.RowIndex < 0)
            {
                return;   // başlık satırına tıklandı
            }

            Randevu? randevu = dgvRandevular.Rows[e.RowIndex].DataBoundItem as Randevu;
            if (randevu == null)
            {
                return;
            }

            // Başka bir randevuya geçildiyse hizmet seçimi ve adet sıfırlanır.
            if (randevu.Id != seciliRandevuId)
            {
                cmbHizmet.SelectedIndex = -1;
                nudAdet.Value = 1;
            }

            seciliRandevuId = randevu.Id;
            cmbHasta.SelectedValue = randevu.HastaId;
            cmbBrans.SelectedValue = randevu.DoktorBransId;   // önce branş (doktor listesi buna göre dolar)
            cmbDoktor.SelectedValue = randevu.DoktorId;
            dtpTarih.Value = randevu.RandevuTarihi.Date;
            dtpSaat.Value = randevu.RandevuTarihi;
            txtAciklama.Text = randevu.Aciklama;
            cmbDurum.SelectedItem = randevu.Durum;
            ButonlariAyarla();
            HizmetleriYenile();   // alttaki tabloda bu randevunun hizmetleri ve toplam tutarı görünür
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            hataGosterildi = false;   // yeni işlem: bu işlemdeki ilk veritabanı hatası gösterilsin
            Randevu randevu = FormdanRandevuOlustur();
            randevu.Id = 0;   // Kaydet her zaman yeni randevu ekler

            try
            {
                string hata = randevuService.Ekle(randevu);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    HataliAlanaOdaklan();
                    return;
                }

                MessageBox.Show("Randevu kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            Randevu randevu = FormdanRandevuOlustur();

            try
            {
                string hata = randevuService.Guncelle(randevu);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    HataliAlanaOdaklan();
                    SilinmisseListeyiYenile();
                    return;
                }

                MessageBox.Show("Randevu güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            // Randevu silinince ona eklenmiş hizmet satırları da veritabanında kendiliğinden silinir.
            DialogResult cevap = MessageBox.Show(
                cmbHasta.Text + " adlı hastanın " + dtpTarih.Value.ToString("dd.MM.yyyy") + " " +
                dtpSaat.Value.ToString("HH:mm") + " randevusunu silmek istediğinize emin misiniz?\n\n" +
                "Bu randevuya eklenmiş hizmet satırları da silinecektir.",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string hata = randevuService.Sil(seciliRandevuId);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SilinmisseListeyiYenile();
                    return;
                }

                MessageBox.Show("Randevu silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            hataGosterildi = false;   // yeni işlem: bu işlemdeki ilk veritabanı hatası gösterilsin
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

        // Seçilen hasta, doktor, tarih ve saatten bir Randevu nesnesi (Model) oluşturur.
        // Hiçbir şey seçilmemişse SelectedValue null olur; Convert.ToInt32(null) 0 verir ve Validator uyarır.
        private Randevu FormdanRandevuOlustur()
        {
            return new Randevu
            {
                Id = seciliRandevuId,
                HastaId = Convert.ToInt32(cmbHasta.SelectedValue),
                DoktorId = Convert.ToInt32(cmbDoktor.SelectedValue),
                RandevuTarihi = dtpTarih.Value.Date + dtpSaat.Value.TimeOfDay,   // tarih + saat
                Aciklama = txtAciklama.Text.Trim(),
                Durum = cmbDurum.SelectedItem as string ?? Randevu.DurumBekliyor
            };
        }

        // Validator'ın bildirdiği ilk hatalı alana imleci götürür.
        private void HataliAlanaOdaklan()
        {
            switch (randevuService.HataliAlan)
            {
                case nameof(Randevu.HastaId): cmbHasta.Focus(); break;
                case nameof(Randevu.DoktorId): cmbDoktor.Focus(); break;
                case nameof(Randevu.RandevuTarihi): dtpTarih.Focus(); break;
                case nameof(Randevu.Durum): cmbDurum.Focus(); break;
                case nameof(Randevu.Aciklama): txtAciklama.Focus(); break;
            }
        }

        // Seçimleri kaldırır, tarihi yarın 09:00 yapar ve imleci hasta listesine koyar.
        // Yeni randevu "Bekliyor" başladığı için durum kutusu da Bekliyor'a döner.
        private void AlanlariTemizle()
        {
            seciliRandevuId = 0;
            cmbHasta.SelectedIndex = -1;
            if (cmbBrans.Items.Count > 0)
            {
                cmbBrans.SelectedIndex = 0;   // "Hepsi"
            }
            cmbDoktor.SelectedIndex = -1;
            cmbDurum.SelectedItem = Randevu.DurumBekliyor;
            dtpTarih.Value = DateTime.Today.AddDays(1);
            dtpSaat.Value = DateTime.Today.AddHours(9);
            txtAciklama.Clear();
            dgvRandevular.ClearSelection();
            HizmetBolumunuTemizle();
            ButonlariAyarla();
            cmbHasta.Focus();
        }

        // Güncelle, Sil ve Durum kutusu sadece tablodan bir randevu seçiliyken etkin olur
        // (yeni randevunun durumu her zaman "Bekliyor"dur).
        private void ButonlariAyarla()
        {
            bool secimVar = seciliRandevuId > 0;
            btnGuncelle.Enabled = secimVar;
            btnSil.Enabled = secimVar;
            cmbDurum.Enabled = secimVar;
            HizmetButonlariniAyarla();
        }

        // ---------------- Randevunun hizmetleri bölümü ----------------

        // Seçili randevunun hizmet satırlarını ve toplam tutarını veritabanından yeniden okur.
        // Randevu seçili değilse bölüm boş gösterilir.
        private void HizmetleriYenile()
        {
            if (seciliRandevuId <= 0)
            {
                dgvRandevuHizmetleri.DataSource = null;
                lblToplamTutar.Text = ToplamTutarYazisi(0);
                HizmetButonlariniAyarla();
                return;
            }

            try
            {
                dgvRandevuHizmetleri.DataSource = randevuHizmetService.RandevuyaGoreListele(seciliRandevuId);
                lblToplamTutar.Text = ToplamTutarYazisi(randevuHizmetService.ToplamTutar(seciliRandevuId));
            }
            catch (Exception ex)
            {
                // Okunamadıysa önceki randevunun hizmetleri ekranda kalmasın; yoksa "Çıkar" başka
                // randevunun satırını gösterir. Tablo boşalınca Çıkar butonu da kapanır.
                dgvRandevuHizmetleri.DataSource = null;
                lblToplamTutar.Text = ToplamTutarYazisi(0);
                VeritabaniHatasiGoster(ex);
            }
            HizmetButonlariniAyarla();
        }

        // Toplam tutarı "Toplam Tutar: 1.250,00 TL" biçiminde yazar.
        private string ToplamTutarYazisi(decimal tutar)
        {
            return "Toplam Tutar: " + tutar.ToString("N2") + " TL";
        }

        // Hizmet bölümünü boşaltır (Temizle, kaydetme, güncelleme ve silme sonrasında).
        private void HizmetBolumunuTemizle()
        {
            cmbHizmet.SelectedIndex = -1;
            nudAdet.Value = 1;
            dgvRandevuHizmetleri.DataSource = null;
            lblToplamTutar.Text = ToplamTutarYazisi(0);
        }

        // Hizmet ekleme kontrolleri sadece bir randevu seçiliyken etkin olur;
        // Çıkar butonu ise ayrıca alttaki tablodan bir hizmet satırı seçilmesini bekler.
        private void HizmetButonlariniAyarla()
        {
            bool randevuSecili = seciliRandevuId > 0;
            cmbHizmet.Enabled = randevuSecili;
            nudAdet.Enabled = randevuSecili;
            btnHizmetEkle.Enabled = randevuSecili;
            btnHizmetCikar.Enabled = randevuSecili && dgvRandevuHizmetleri.SelectedRows.Count > 0;
        }

        // Hizmet tablosu dolunca ilk satır kendiliğinden seçili gelmesin (Çıkar butonu yanlışlıkla etkin olmasın).
        private void dgvRandevuHizmetleri_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvRandevuHizmetleri.ClearSelection();
        }

        // Hizmet tablosunda seçim değişince Çıkar butonunun durumu güncellenir.
        private void dgvRandevuHizmetleri_SelectionChanged(object sender, EventArgs e)
        {
            HizmetButonlariniAyarla();
        }

        // Seçili randevuya, listeden seçilen hizmeti verilen adetle ekler.
        // Birim fiyat formdan gönderilmez; Service hizmetin o anki fiyatını kendisi kopyalar.
        private void btnHizmetEkle_Click(object sender, EventArgs e)
        {
            hataGosterildi = false;   // yeni işlem: bu işlemdeki ilk veritabanı hatası gösterilsin
            // Hizmet seçilmemişse HizmetId 0 gider; uyarı mesajını Validator verir.
            Hizmet? hizmet = cmbHizmet.SelectedItem as Hizmet;
            int hizmetId = 0;
            if (hizmet != null)
            {
                hizmetId = hizmet.Id;
            }

            RandevuHizmeti satir = new RandevuHizmeti
            {
                RandevuId = seciliRandevuId,
                HizmetId = hizmetId,
                Adet = (int)nudAdet.Value
            };

            try
            {
                string hata = randevuHizmetService.Ekle(satir);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    HizmetHataliAlanaOdaklan();
                    SilinmisseListeyiYenile();   // randevu başka bir yerden silinmişse liste yenilenir
                    if (hizmetId > 0 && hizmetService.Getir(hizmetId) == null)
                    {
                        // Seçilen hizmet fiyat listesinden silinmişse hizmet listesi kendiliğinden yenilenir.
                        cmbHizmet.DataSource = hizmetService.AktifleriListele();
                        cmbHizmet.SelectedIndex = -1;
                    }
                    return;
                }

                cmbHizmet.SelectedIndex = -1;
                nudAdet.Value = 1;
                HizmetleriYenile();
                ListeyiYenileSeciliKalsin();   // tablodaki "Toplam (TL)" sütunu da güncellensin
                MessageBox.Show("Hizmet randevuya eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbHizmet.Focus();
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        // Alttaki tabloda seçili hizmet satırını, onay aldıktan sonra randevudan çıkarır.
        private void btnHizmetCikar_Click(object sender, EventArgs e)
        {
            hataGosterildi = false;   // yeni işlem: bu işlemdeki ilk veritabanı hatası gösterilsin
            RandevuHizmeti? satir = null;
            if (dgvRandevuHizmetleri.SelectedRows.Count > 0)
            {
                satir = dgvRandevuHizmetleri.SelectedRows[0].DataBoundItem as RandevuHizmeti;
            }
            if (satir == null)
            {
                MessageBox.Show("Çıkarmak için tablodan bir hizmet satırı seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Yanlışlıkla Enter'a basılırsa çıkarılmasın diye varsayılan cevap "Hayır".
            DialogResult cevap = MessageBox.Show(
                satir.HizmetAd + " hizmetini bu randevudan çıkarmak istediğinize emin misiniz?",
                "Çıkarma Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Seçili randevunun Id'si de gönderilir: Service, satırın bu randevuya ait olduğunu doğrular.
                string hata = randevuHizmetService.Sil(satir.Id, seciliRandevuId);
                if (hata != "")
                {
                    MessageBox.Show(hata, "Çıkarılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SilinmisseListeyiYenile();   // randevunun kendisi silinmişse kutular ve liste yenilenir
                    HizmetleriYenile();          // hizmet tablosu da kendiliğinden yenilenir
                    return;
                }

                HizmetleriYenile();
                ListeyiYenileSeciliKalsin();
                MessageBox.Show("Hizmet randevudan çıkarıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        // Randevu listesini yeniler ama seçili randevuyu kaybetmez:
        // aynı Id'li satırı bulup tekrar seçer ve kaydırma yerini korur.
        // (Liste yenilenince DataBindingComplete seçimi temizler; seçim ondan sonra burada geri verilir.)
        private void ListeyiYenileSeciliKalsin()
        {
            int ilkGorunenSatir = dgvRandevular.FirstDisplayedScrollingRowIndex;
            ListeyiYenile();

            if (ilkGorunenSatir >= 0 && ilkGorunenSatir < dgvRandevular.Rows.Count)
            {
                dgvRandevular.FirstDisplayedScrollingRowIndex = ilkGorunenSatir;
            }

            foreach (DataGridViewRow satir in dgvRandevular.Rows)
            {
                Randevu? randevu = satir.DataBoundItem as Randevu;
                if (randevu != null && randevu.Id == seciliRandevuId)
                {
                    dgvRandevular.CurrentCell = satir.Cells[colRandevuTarihi.Index];   // satır görünmüyorsa oraya kaydırır
                    satir.Selected = true;
                    break;
                }
            }
        }

        // Hizmet eklenirken Validator'ın bildirdiği hatalı alana imleci götürür.
        private void HizmetHataliAlanaOdaklan()
        {
            switch (randevuHizmetService.HataliAlan)
            {
                case nameof(RandevuHizmeti.HizmetId): cmbHizmet.Focus(); break;
                case nameof(RandevuHizmeti.Adet): nudAdet.Focus(); break;
                case nameof(RandevuHizmeti.RandevuId): dgvRandevular.Focus(); break;
            }
        }

        // Hizmet listesi veya adet kutusundayken Enter tuşu randevuyu kaydetmesin, hizmeti eklesin.
        private void HizmetGirisi_Enter(object sender, EventArgs e)
        {
            AcceptButton = btnHizmetEkle;
        }

        private void HizmetGirisi_Leave(object sender, EventArgs e)
        {
            AcceptButton = btnKaydet;
        }

        // "Kayıt bulunamadı, listeyi yenileyin" uyarısından sonra çağrılır: seçili randevu başka bir yerden
        // silinmişse kutular temizlenir ve liste kendiliğinden yenilenir (ayrı bir yenile düğmesi yoktur).
        private void SilinmisseListeyiYenile()
        {
            if (seciliRandevuId > 0 && randevuService.Getir(seciliRandevuId) == null)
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
