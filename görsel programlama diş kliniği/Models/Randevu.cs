namespace DisKlinigi.Models
{
    // "randevular" tablosundaki bir satırı temsil eden model sınıfı.
    // HastaId ve DoktorId, randevunun hangi hasta ve doktora ait olduğunu gösterir (foreign key).
    public class Randevu
    {
        // Durum sütununa yazılabilecek değerler (tablodaki ENUM ile aynı).
        public const string DurumBekliyor = "Bekliyor";
        public const string DurumTamamlandi = "Tamamlandı";
        public const string DurumIptal = "İptal";
        public static readonly string[] Durumlar = { DurumBekliyor, DurumTamamlandi, DurumIptal };

        public int Id { get; set; }
        public int HastaId { get; set; }
        public int DoktorId { get; set; }
        public DateTime RandevuTarihi { get; set; }
        public string Aciklama { get; set; } = "";
        public string Durum { get; set; } = DurumBekliyor;

        // Aşağıdaki alanlar tabloda sütun olarak yoktur.
        // Listelerken JOIN ile doldurulur ki ekranda numara yerine isim görünsün.
        public string HastaAdSoyad { get; set; } = "";
        public string DoktorAdSoyad { get; set; } = "";
        public int DoktorBransId { get; set; }   // satır seçilince Branş kutusunu doğru göstermek için
        public decimal ToplamTutar { get; set; } // randevudaki hizmetlerin toplamı (adet x birim fiyat)
    }
}
