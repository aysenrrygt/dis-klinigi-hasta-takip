using DisKlinigi.Models;
using DisKlinigi.Repositories;

namespace DisKlinigi.Validators
{
    // Randevuya hizmet ekleme/çıkarma işleminin kurallara uyup uymadığını kontrol eder.
    // Hata varsa Türkçe mesaj döner, hata yoksa boş metin ("") döner.
    public class RandevuHizmetValidator
    {
        private RandevuHizmetRepository randevuHizmetRepository;
        private RandevuRepository randevuRepository;
        private HizmetRepository hizmetRepository;

        // Son kontrolde hatalı bulunan ilk alanın adı (örn. "Adet"). Hata yoksa boştur.
        public string HataliAlan { get; private set; } = "";

        // Randevu var mı, hizmet aktif mi, hizmet zaten ekli mi gibi kontroller için
        // Service kendi repository nesnelerini buraya verir.
        public RandevuHizmetValidator(RandevuHizmetRepository randevuHizmetRepository,
            RandevuRepository randevuRepository, HizmetRepository hizmetRepository)
        {
            this.randevuHizmetRepository = randevuHizmetRepository;
            this.randevuRepository = randevuRepository;
            this.hizmetRepository = hizmetRepository;
        }

        // Hizmet eklemeden önce çağrılır: randevu ve hizmet seçilmiş mi, randevu duruyor mu,
        // hizmet aktif mi, adet geçerli mi, bu hizmet bu randevuda zaten var mı?
        public string Dogrula(RandevuHizmeti satir)
        {
            List<string> hatalar = new List<string>();
            HataliAlan = "";

            // Randevu: listeden seçilmiş olmalı ve veritabanında hâlâ durmalı.
            bool randevuGecerli = false;
            if (satir.RandevuId <= 0)
            {
                HataEkle(hatalar, "Hizmet eklemek için önce listeden bir randevu seçin.", nameof(RandevuHizmeti.RandevuId));
            }
            else if (randevuRepository.Getir(satir.RandevuId) == null)
            {
                HataEkle(hatalar, "Randevu bulunamadı. Silinmiş olabilir; listeyi yenileyin.", nameof(RandevuHizmeti.RandevuId));
            }
            else
            {
                randevuGecerli = true;
            }

            // Hizmet: seçilmiş olmalı, veritabanında durmalı ve aktif olmalı (pasif hizmet yeni randevuya eklenemez).
            bool hizmetGecerli = false;
            if (satir.HizmetId <= 0)
            {
                HataEkle(hatalar, "Lütfen bir hizmet seçin.", nameof(RandevuHizmeti.HizmetId));
            }
            else
            {
                Hizmet? hizmet = hizmetRepository.Getir(satir.HizmetId);
                if (hizmet == null)
                {
                    HataEkle(hatalar, "Seçilen hizmet bulunamadı. Silinmiş olabilir; listeyi yenileyin.", nameof(RandevuHizmeti.HizmetId));
                }
                else if (!hizmet.Aktif)
                {
                    HataEkle(hatalar, "Bu hizmet pasif olduğu için randevuya eklenemez.", nameof(RandevuHizmeti.HizmetId));
                }
                else
                {
                    hizmetGecerli = true;
                }
            }

            // Adet 1 ile 99 arasında olmalı.
            if (satir.Adet < 1)
            {
                HataEkle(hatalar, "Adet en az 1 olmalıdır.", nameof(RandevuHizmeti.Adet));
            }
            else if (satir.Adet > 99)
            {
                HataEkle(hatalar, "Adet en fazla 99 olabilir.", nameof(RandevuHizmeti.Adet));
            }

            // Aynı hizmet aynı randevuya iki ayrı satır olarak eklenmez (tabloda da UNIQUE kural var).
            // Bu kontrol sadece randevu ve hizmet geçerliyse yapılır.
            if (randevuGecerli && hizmetGecerli &&
                randevuHizmetRepository.HizmetEkliMi(satir.RandevuId, satir.HizmetId))
            {
                HataEkle(hatalar, "Bu hizmet bu randevuya zaten eklenmiş. Adedi değiştirmek için önce çıkarıp yeniden ekleyin.",
                    nameof(RandevuHizmeti.HizmetId));
            }

            return string.Join("\n", hatalar);
        }

        // Hizmet çıkarmadan önce çağrılır: satır seçilmiş mi, hâlâ kayıtlı mı ve ekranda seçili randevuya mı ait?
        // randevuId: formda seçili randevu. Ekranda eski bir liste kalmışsa başka randevunun satırı silinmesin.
        public string SilmeDogrula(int satirId, int randevuId)
        {
            HataliAlan = "";
            if (satirId <= 0)
            {
                return "Çıkarmak için tablodan bir hizmet satırı seçin.";
            }

            RandevuHizmeti? satir = randevuHizmetRepository.Getir(satirId);
            if (satir == null)
            {
                return "Bu hizmet satırı bulunamadı. Silinmiş olabilir; listeyi yenileyin.";
            }
            if (satir.RandevuId != randevuId)
            {
                return "Bu hizmet satırı seçili randevuya ait değil, çıkarılmadı.\n" +
                       "Liste yenilendi; lütfen satırı yeniden seçin.";
            }
            return "";
        }

        // Hatayı listeye ekler; bu ilk hataysa hangi alanda olduğunu da not eder.
        private void HataEkle(List<string> hatalar, string mesaj, string alan)
        {
            hatalar.Add(mesaj);
            if (HataliAlan == "")
            {
                HataliAlan = alan;
            }
        }
    }
}
