namespace DisKlinigi.Forms
{
    // Uygulamanın ana penceresi: solda menü, üstte başlık, ortada içerik paneli.
    // Menüden seçilen ekran (HastaForm, DoktorForm...) ayrı pencere olarak değil, içerik panelinin içinde açılır.
    // Her menü tıklamasında ekran yeniden oluşturulur; bu yüzden açılan ekran her zaman güncel veriyi gösterir.
    public partial class AnaForm : Form
    {
        private Form? aktifEkran;          // içerik panelinde o an açık olan ekran
        private Button? seciliMenuButonu;  // vurgulanan menü butonu

        public AnaForm()
        {
            InitializeComponent();
            TemayiUygula();
        }

        // Renkleri Tema sınıfından alıp kontrollere verir.
        private void TemayiUygula()
        {
            BackColor = Tema.Zemin;
            pnlMenu.BackColor = Tema.MenuArkaPlan;
            lblLogo.ForeColor = Tema.Beyaz;
            icoLogo.IconColor = Tema.MenuSeciliYazi;
            pnlBaslik.BackColor = Tema.Beyaz;
            lblBaslik.ForeColor = Tema.YaziKoyu;
            pnlIcerik.BackColor = Tema.Zemin;

            Tema.MenuButonStil(btnHastalar);
            Tema.MenuButonStil(btnDoktorlar);
            Tema.MenuButonStil(btnRandevular);
            Tema.MenuButonStil(btnHizmetler);
            Tema.MenuButonStil(btnCikis);
        }

        // Program açılınca hasta ekranı ile başlar.
        private void AnaForm_Load(object sender, EventArgs e)
        {
            EkraniAc(new HastaForm(), btnHastalar, "Hasta İşlemleri");
        }

        private void btnHastalar_Click(object sender, EventArgs e)
        {
            EkraniAc(new HastaForm(), btnHastalar, "Hasta İşlemleri");
        }

        private void btnDoktorlar_Click(object sender, EventArgs e)
        {
            EkraniAc(new DoktorForm(), btnDoktorlar, "Doktor İşlemleri");
        }

        private void btnRandevular_Click(object sender, EventArgs e)
        {
            EkraniAc(new RandevuForm(), btnRandevular, "Randevu İşlemleri");
        }

        // Hizmetler (fiyat listesi) ekranını açar.
        private void btnHizmetler_Click(object sender, EventArgs e)
        {
            EkraniAc(new HizmetForm(), btnHizmetler, "Hizmetler / Fiyat Listesi");
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Verilen ekranı içerik panelinin içine yerleştirir, başlığı yazar ve menü butonunu vurgular.
        private void EkraniAc(Form ekran, Button menuButonu, string baslik)
        {
            // Önceki ekran açıksa kapatılır (aynı anda tek ekran görünür).
            if (aktifEkran != null)
            {
                aktifEkran.Close();
            }

            aktifEkran = ekran;
            ekran.TopLevel = false;                        // ayrı pencere değil, panelin içinde bir kontrol gibi davransın
            ekran.FormBorderStyle = FormBorderStyle.None;  // kendi başlık çubuğu görünmesin
            ekran.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(ekran);
            ekran.Show();

            lblBaslik.Text = baslik;

            if (seciliMenuButonu != null)
            {
                Tema.MenuButonSecili(seciliMenuButonu, false);
            }
            seciliMenuButonu = menuButonu;
            Tema.MenuButonSecili(menuButonu, true);
        }
    }
}
