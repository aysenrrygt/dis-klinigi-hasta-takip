namespace DisKlinigi.Models
{
    // "hizmetler" tablosundaki bir satırı (fiyat listesindeki bir kalemi) temsil eden model sınıfı.
    // Sadece veri taşır; içinde iş kuralı veya SQL yoktur.
    public class Hizmet
    {
        // Kategori sütununa yazılabilecek değerler (tablodaki ENUM ile aynı sırada).
        // Form ComboBox'ları bu listeden doldurur, Validator da bu listeye göre kontrol eder.
        public static readonly string[] Kategoriler =
            { "Muayene", "Görüntüleme", "Dolgu ve Kanal", "Cerrahi", "Protez", "Ortodonti", "Diğer" };

        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public string Kategori { get; set; } = "";
        public decimal Fiyat { get; set; }        // KDV dahil, TL
        public bool Aktif { get; set; } = true;   // false ise yeni randevuya eklenemez

        // Tabloda sütun değildir; randevu ekranındaki hizmet listesinde
        // "Diş çekimi (2.475,00 TL)" gibi gösterilir.
        public string AdFiyat
        {
            get { return Ad + " (" + Fiyat.ToString("N2") + " TL)"; }
        }
    }
}
