namespace DisKlinigi.Models
{
    // "hastalar" tablosundaki bir satırı temsil eden model sınıfı.
    // Sadece veri taşır; içinde iş kuralı veya SQL yoktur.
    public class Hasta
    {
        // Cinsiyet sütununa yazılabilecek değerler (tablodaki ENUM ile aynı sırada).
        // Form ComboBox'ı bu listeden doldurur, Validator da bu listeye göre kontrol eder.
        public static readonly string[] Cinsiyetler = { "Kadın", "Erkek", "Belirtilmemiş" };

        public int Id { get; set; }
        public string TcKimlikNo { get; set; } = "";
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string Telefon { get; set; } = "";
        public DateTime DogumTarihi { get; set; }
        public string Cinsiyet { get; set; } = "";
        public string Notlar { get; set; } = "";   // alerji, kronik hastalık, kullandığı ilaç (boş olabilir)

        // Tabloda sütun değildir; ad ve soyadı birleştirir (randevu ekranındaki listede gösterilir).
        public string AdSoyad
        {
            get { return Ad + " " + Soyad; }
        }
    }
}
