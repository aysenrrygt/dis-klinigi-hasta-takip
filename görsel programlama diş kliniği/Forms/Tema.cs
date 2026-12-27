using FontAwesome.Sharp;

namespace DisKlinigi.Forms
{
    // Uygulamanın bütün renkleri burada tanımlıdır; bir rengi değiştirmek için sadece bu dosyayı değiştirmek yeter.
    // Formlar açılırken bu sınıftaki metotlarla butonlara ve tablolara renk verilir.
    public static class Tema
    {
        // --- Renk paleti ---
        public static readonly Color MenuArkaPlan = Color.FromArgb(24, 34, 58);      // koyu lacivert
        public static readonly Color MenuUzerinde = Color.FromArgb(36, 50, 82);      // fare menü butonunun üstündeyken
        public static readonly Color MenuSecili = Color.FromArgb(44, 62, 102);       // seçili menü butonu
        public static readonly Color MenuYazi = Color.FromArgb(200, 208, 224);
        public static readonly Color MenuSeciliYazi = Color.FromArgb(64, 214, 196);  // açık turkuaz (koyu zeminde okunur)

        public static readonly Color Zemin = Color.FromArgb(243, 245, 248);          // açık gri
        public static readonly Color Beyaz = Color.White;
        public static readonly Color YaziKoyu = Color.FromArgb(33, 41, 54);
        public static readonly Color YaziSoluk = Color.FromArgb(100, 112, 128);

        public static readonly Color Vurgu = Color.FromArgb(0, 150, 136);            // turkuaz - tek vurgu rengi
        public static readonly Color VurguKoyu = Color.FromArgb(0, 121, 107);
        public static readonly Color Tehlike = Color.FromArgb(211, 47, 47);          // kırmızı - Sil butonu
        public static readonly Color TehlikeKoyu = Color.FromArgb(176, 32, 32);
        public static readonly Color Ikincil = Color.FromArgb(120, 130, 145);        // gri - Temizle butonu
        public static readonly Color IkincilKoyu = Color.FromArgb(95, 105, 120);
        public static readonly Color Pasif = Color.FromArgb(214, 219, 225);          // etkin olmayan buton

        public static readonly Color TabloCizgi = Color.FromArgb(226, 230, 236);
        public static readonly Color TabloZebra = Color.FromArgb(243, 249, 248);
        public static readonly Color TabloSecili = Color.FromArgb(178, 223, 219);

        // Normal butonu (Kaydet, Sil...) düz, kenarlıksız ve verilen renkte yapar.
        // Fare üstüne gelince "uzerindeRenk" rengine döner; buton pasifken gri görünür.
        public static void ButonStil(Button buton, Color renk, Color uzerindeRenk)
        {
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.FlatAppearance.MouseOverBackColor = uzerindeRenk;
            buton.FlatAppearance.MouseDownBackColor = uzerindeRenk;
            buton.ForeColor = Beyaz;
            buton.Cursor = Cursors.Hand;
            ButonRenginiAyarla(buton, renk);

            buton.EnabledChanged += (sender, e) => ButonRenginiAyarla(buton, renk);
        }

        // Sol menüdeki butonları koyu zemine uygun hale getirir.
        public static void MenuButonStil(Button buton)
        {
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.FlatAppearance.MouseOverBackColor = MenuUzerinde;
            buton.FlatAppearance.MouseDownBackColor = MenuSecili;
            buton.Cursor = Cursors.Hand;
            MenuButonSecili(buton, false);
        }

        // Menü butonunu seçili (vurgulu) ya da normal görünüme getirir.
        public static void MenuButonSecili(Button buton, bool secili)
        {
            buton.BackColor = secili ? MenuSecili : MenuArkaPlan;
            buton.ForeColor = secili ? MenuSeciliYazi : MenuYazi;
            if (buton is IconButton ikonluButon)
            {
                ikonluButon.IconColor = buton.ForeColor;
            }
        }

        // DataGridView'e renk verir: koyu başlık satırı, zebra satırlar, açık turkuaz seçim.
        public static void TabloStil(DataGridView tablo)
        {
            tablo.BackgroundColor = Beyaz;
            tablo.BorderStyle = BorderStyle.None;
            tablo.GridColor = TabloCizgi;
            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.EnableHeadersVisualStyles = false;   // başlık rengini Windows değil biz belirleyelim

            tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = MenuArkaPlan;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Beyaz;
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = MenuArkaPlan;
            tablo.ColumnHeadersDefaultCellStyle.SelectionForeColor = Beyaz;

            tablo.DefaultCellStyle.BackColor = Beyaz;
            tablo.DefaultCellStyle.ForeColor = YaziKoyu;
            tablo.DefaultCellStyle.SelectionBackColor = TabloSecili;
            tablo.DefaultCellStyle.SelectionForeColor = YaziKoyu;
            tablo.AlternatingRowsDefaultCellStyle.BackColor = TabloZebra;
        }

        // Butonun zemin rengini etkin/pasif durumuna göre ayarlar.
        private static void ButonRenginiAyarla(Button buton, Color renk)
        {
            buton.BackColor = buton.Enabled ? renk : Pasif;
            if (buton is IconButton ikonluButon)
            {
                ikonluButon.IconColor = buton.Enabled ? Beyaz : YaziSoluk;
            }
        }
    }
}
