namespace DisKlinigi.Models
{
    // "doktorlar" tablosundaki bir satırı temsil eden model sınıfı.
    // Sadece veri taşır; içinde iş kuralı veya SQL yoktur.
    public class Doktor
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public int BransId { get; set; }          // branslar tablosuna bağlanır (foreign key)
        public string Telefon { get; set; } = "";

        // Tabloda sütun değildir; listelerken branslar tablosuyla JOIN yapılıp doldurulur.
        public string BransAd { get; set; } = "";

        // Tabloda sütun değildir; randevu ekranındaki listede "Selin Arslan (Ortodonti)" gibi gösterilir.
        public string AdSoyadBrans
        {
            get { return Ad + " " + Soyad + " (" + BransAd + ")"; }
        }
    }
}
