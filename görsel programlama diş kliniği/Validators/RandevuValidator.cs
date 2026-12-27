using DisKlinigi.Models;
using DisKlinigi.Repositories;

namespace DisKlinigi.Validators
{
    // Randevu bilgilerinin kurallara uyup uymadığını kontrol eder.
    // Hata varsa Türkçe mesaj döner, hata yoksa boş metin ("") döner.
    public class RandevuValidator
    {
        private RandevuRepository randevuRepository;
        private HastaRepository hastaRepository;
        private DoktorRepository doktorRepository;

        // Son kontrolde hatalı bulunan ilk alanın adı (örn. "RandevuTarihi").
        // Form bu bilgiyle imleci ilgili kutuya götürür. Hata yoksa boştur.
        public string HataliAlan { get; private set; } = "";

        // Çift randevu kontrolü, güncellemede eski tarihi okumak ve seçilen hasta/doktorun
        // hâlâ kayıtlı olduğunu görmek için Service repository nesnelerini buraya verir.
        public RandevuValidator(RandevuRepository randevuRepository, HastaRepository hastaRepository,
            DoktorRepository doktorRepository)
        {
            this.randevuRepository = randevuRepository;
            this.hastaRepository = hastaRepository;
            this.doktorRepository = doktorRepository;
        }

        // Yeni randevu eklenmeden önce çağrılır. Tarih geçmişte olamaz.
        public string Dogrula(Randevu randevu)
        {
            return KurallariKontrolEt(randevu, true);
        }

        // Güncellemeden önce çağrılır.
        // Geçmiş tarih kontrolü sadece tarih değiştirildiyse yapılır; böylece tarihi geçmiş
        // eski bir randevunun açıklaması, tarihine dokunmadan güncellenebilir.
        public string GuncellemeDogrula(Randevu randevu)
        {
            HataliAlan = "";
            if (randevu.Id <= 0)
            {
                return "Güncellemek için listeden bir randevu seçin.";
            }

            Randevu? eskiRandevu = randevuRepository.Getir(randevu.Id);
            if (eskiRandevu == null)
            {
                return "Kayıt bulunamadı, listeyi yenileyin.\n" +
                       "Seçili randevu başka bir yerden silinmiş olabilir.";
            }

            bool tarihDegisti = eskiRandevu.RandevuTarihi != randevu.RandevuTarihi;
            return KurallariKontrolEt(randevu, tarihDegisti);
        }

        // Silmeden önce çağrılır: listeden bir randevu seçilmiş mi ve randevu hâlâ kayıtlı mı?
        public string SilmeDogrula(int randevuId)
        {
            HataliAlan = "";
            if (randevuId <= 0)
            {
                return "Silmek için listeden bir randevu seçin.";
            }
            // Randevu ekranda seçiliyken başka bir yerden silinmiş olabilir.
            if (randevuRepository.Getir(randevuId) == null)
            {
                return "Kayıt bulunamadı, listeyi yenileyin.\n" +
                       "Seçili randevu başka bir yerden silinmiş olabilir.";
            }
            return "";
        }

        // Ekleme ve güncellemenin ortak kontrolleri. Bulduğu tüm hataları alt alta yazar.
        // gecmisTarihKontrolEt: true ise geçmiş tarihli randevuya izin verilmez.
        private string KurallariKontrolEt(Randevu randevu, bool gecmisTarihKontrolEt)
        {
            List<string> hatalar = new List<string>();
            HataliAlan = "";

            // Listede görünen hasta/doktor, ekran açıkken başka bir yerden silinmiş olabilir.
            bool doktorVar = false;
            if (randevu.HastaId <= 0)
            {
                HataEkle(hatalar, "Lütfen bir hasta seçin.", nameof(Randevu.HastaId));
            }
            else if (hastaRepository.Getir(randevu.HastaId) == null)
            {
                HataEkle(hatalar, "Seçilen hasta bulunamadı, silinmiş olabilir. " +
                    "Randevular ekranını yeniden açıp hastayı tekrar seçin.", nameof(Randevu.HastaId));
            }

            if (randevu.DoktorId <= 0)
            {
                HataEkle(hatalar, "Lütfen bir doktor seçin.", nameof(Randevu.DoktorId));
            }
            else if (doktorRepository.Getir(randevu.DoktorId) == null)
            {
                HataEkle(hatalar, "Seçilen doktor bulunamadı, silinmiş olabilir. " +
                    "Randevular ekranını yeniden açıp doktoru tekrar seçin.", nameof(Randevu.DoktorId));
            }
            else
            {
                doktorVar = true;
            }

            if (gecmisTarihKontrolEt && randevu.RandevuTarihi < DateTime.Now)
            {
                HataEkle(hatalar, "Geçmiş bir tarih veya saate randevu verilemez.", nameof(Randevu.RandevuTarihi));
            }

            if (!Randevu.Durumlar.Contains(randevu.Durum))
            {
                HataEkle(hatalar, "Durum Bekliyor, Tamamlandı veya İptal olmalıdır.", nameof(Randevu.Durum));
            }

            if (randevu.Aciklama.Length > 255)
            {
                HataEkle(hatalar, "Açıklama en fazla 255 karakter olabilir.", nameof(Randevu.Aciklama));
            }

            // Çift randevu kontrolü sadece doktor seçilmiş ve kayıtlıysa yapılır.
            // İptal edilen randevu doktorun saatini doldurmaz, bu yüzden onda kontrol gerekmez.
            // randevu.Id: yeni randevuda 0'dır; güncellemede randevunun kendisi "dolu" sayılmaz.
            if (doktorVar && randevu.Durum != Randevu.DurumIptal &&
                randevuRepository.DoktorSaatiDoluMu(randevu.DoktorId, randevu.RandevuTarihi, randevu.Id))
            {
                HataEkle(hatalar, "Seçilen doktorun bu tarih ve saatte başka bir randevusu var. Lütfen başka bir saat seçin.",
                    nameof(Randevu.RandevuTarihi));
            }

            return string.Join("\n", hatalar);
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
