namespace DisKlinigi.Models
{
    // "branslar" tablosundaki bir satırı temsil eden model sınıfı (örn. Ortodonti).
    // Branşların ayrı bir ekranı yoktur; kayıtlar SQL dosyasından gelir.
    public class Brans
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
    }
}
