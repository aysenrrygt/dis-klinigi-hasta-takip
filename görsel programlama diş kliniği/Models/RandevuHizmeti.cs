namespace DisKlinigi.Models
{
    // "randevu_hizmetleri" tablosundaki bir satırı temsil eden model sınıfı:
    // bir randevuda yapılan bir hizmet, adedi ve o andaki birim fiyatı.
    public class RandevuHizmeti
    {
        public int Id { get; set; }
        public int RandevuId { get; set; }
        public int HizmetId { get; set; }
        public int Adet { get; set; } = 1;

        // Hizmet randevuya eklendiği andaki fiyatın kopyası.
        // Fiyat listesi sonradan değişse de bu değer değişmez.
        public decimal BirimFiyat { get; set; }

        // Tabloda sütun değildir; listelerken hizmetler tablosuyla JOIN yapılıp doldurulur.
        public string HizmetAd { get; set; } = "";

        // Tabloda sütun değildir; bu satırın tutarı (adet x birim fiyat).
        public decimal Tutar
        {
            get { return Adet * BirimFiyat; }
        }
    }
}
