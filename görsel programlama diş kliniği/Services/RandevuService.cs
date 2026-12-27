using DisKlinigi.Models;
using DisKlinigi.Repositories;
using DisKlinigi.Validators;

namespace DisKlinigi.Services
{
    // Formun randevu işlemleri için konuştuğu tek sınıf.
    // Kaydetmeden/silmeden önce RandevuValidator'a kontrol ettirir, sorun yoksa RandevuRepository'yi çağırır.
    public class RandevuService
    {
        private RandevuRepository randevuRepository;
        private RandevuValidator randevuValidator;

        public RandevuService()
        {
            randevuRepository = new RandevuRepository();
            randevuValidator = new RandevuValidator(randevuRepository, new HastaRepository(), new DoktorRepository());
        }

        // Tüm randevuları hasta ve doktor isimleriyle birlikte getirir.
        public List<Randevu> Listele()
        {
            return randevuRepository.Listele();
        }

        // Hasta veya doktor adında aranan metin geçen randevuları getirir. Metin boşsa hepsini getirir.
        public List<Randevu> Ara(string aranan)
        {
            if (string.IsNullOrWhiteSpace(aranan))
            {
                return randevuRepository.Listele();
            }
            return randevuRepository.Ara(aranan.Trim());
        }

        // Id'si verilen randevuyu getirir; bulunamazsa null döner.
        public Randevu? Getir(int id)
        {
            return randevuRepository.Getir(id);
        }

        // Son Ekle/Guncelle işleminde hatalı bulunan ilk alanın adı (form odaklanmak için kullanır).
        public string HataliAlan
        {
            get { return randevuValidator.HataliAlan; }
        }

        // Randevuyu ekler. Başarılıysa "" döner, değilse ekranda gösterilecek hata mesajını döner.
        // Yeni randevu her zaman "Bekliyor" durumunda başlar; durum sonradan güncellemeyle değişir.
        public string Ekle(Randevu randevu)
        {
            randevu.RandevuTarihi = SaniyeleriSifirla(randevu.RandevuTarihi);
            randevu.Durum = Randevu.DurumBekliyor;

            string hata = randevuValidator.Dogrula(randevu);
            if (hata != "")
            {
                return hata;
            }

            randevuRepository.Ekle(randevu);
            return "";
        }

        // Randevuyu günceller. Başarılıysa "" döner, değilse hata mesajını döner.
        public string Guncelle(Randevu randevu)
        {
            randevu.RandevuTarihi = SaniyeleriSifirla(randevu.RandevuTarihi);

            string hata = randevuValidator.GuncellemeDogrula(randevu);
            if (hata != "")
            {
                return hata;
            }

            randevuRepository.Guncelle(randevu);
            return "";
        }

        // Randevuyu siler. Başarılıysa "" döner, değilse hata mesajını döner.
        public string Sil(int id)
        {
            string hata = randevuValidator.SilmeDogrula(id);
            if (hata != "")
            {
                return hata;
            }

            randevuRepository.Sil(id);
            return "";
        }

        // Randevular dakika hassasiyetinde tutulur (örn. 10:30:00).
        // Saniye kalırsa 10:30:00 ile 10:30:15 farklı sayılır ve çift randevu kontrolü atlanabilir.
        private DateTime SaniyeleriSifirla(DateTime tarih)
        {
            return new DateTime(tarih.Year, tarih.Month, tarih.Day, tarih.Hour, tarih.Minute, 0);
        }
    }
}
