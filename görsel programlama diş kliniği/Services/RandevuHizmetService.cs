using DisKlinigi.Models;
using DisKlinigi.Repositories;
using DisKlinigi.Validators;

namespace DisKlinigi.Services
{
    // Formun "randevuya hizmet ekle / çıkar" işlemleri için konuştuğu sınıf.
    // Eklemeden önce RandevuHizmetValidator'a kontrol ettirir; birim fiyatı o anki fiyat listesinden kopyalar.
    public class RandevuHizmetService
    {
        private RandevuHizmetRepository randevuHizmetRepository;
        private HizmetRepository hizmetRepository;
        private RandevuHizmetValidator randevuHizmetValidator;

        public RandevuHizmetService()
        {
            randevuHizmetRepository = new RandevuHizmetRepository();
            hizmetRepository = new HizmetRepository();
            randevuHizmetValidator = new RandevuHizmetValidator(
                randevuHizmetRepository, new RandevuRepository(), hizmetRepository);
        }

        // Bir randevunun hizmet satırlarını getirir.
        public List<RandevuHizmeti> RandevuyaGoreListele(int randevuId)
        {
            return randevuHizmetRepository.RandevuyaGoreListele(randevuId);
        }

        // Randevunun toplam tutarını getirir.
        public decimal ToplamTutar(int randevuId)
        {
            return randevuHizmetRepository.ToplamTutar(randevuId);
        }

        // Son Ekle işleminde hatalı bulunan ilk alanın adı (form odaklanmak için kullanır).
        public string HataliAlan
        {
            get { return randevuHizmetValidator.HataliAlan; }
        }

        // Randevuya hizmet ekler. Başarılıysa "" döner, değilse hata mesajını döner.
        // BirimFiyat formdan alınmaz: hizmetin o anki fiyatı buradan kopyalanır.
        public string Ekle(RandevuHizmeti satir)
        {
            string hata = randevuHizmetValidator.Dogrula(satir);
            if (hata != "")
            {
                return hata;
            }

            // Validator hizmetin var olduğunu doğruladı; yine de arada silinmiş olabilir diye kontrol edilir.
            Hizmet? hizmet = hizmetRepository.Getir(satir.HizmetId);
            if (hizmet == null)
            {
                return "Seçilen hizmet bulunamadı. Silinmiş olabilir; listeyi yenileyin.";
            }

            // Fiyatın o anki kopyası; fiyat listesi sonradan değişse de bu randevunun tutarı değişmez.
            satir.BirimFiyat = hizmet.Fiyat;

            randevuHizmetRepository.Ekle(satir);
            return "";
        }

        // Hizmet satırını randevudan çıkarır. Başarılıysa "" döner, değilse hata mesajını döner.
        // randevuId: formda seçili randevu; satır başka bir randevuya aitse silinmez.
        public string Sil(int satirId, int randevuId)
        {
            string hata = randevuHizmetValidator.SilmeDogrula(satirId, randevuId);
            if (hata != "")
            {
                return hata;
            }

            randevuHizmetRepository.Sil(satirId);
            return "";
        }
    }
}
