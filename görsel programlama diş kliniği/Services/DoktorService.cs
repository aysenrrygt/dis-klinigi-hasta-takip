using DisKlinigi.Models;
using DisKlinigi.Repositories;
using DisKlinigi.Validators;

namespace DisKlinigi.Services
{
    // Formun doktor işlemleri için konuştuğu tek sınıf.
    // Kaydetmeden/silmeden önce DoktorValidator'a kontrol ettirir, sorun yoksa DoktorRepository'yi çağırır.
    public class DoktorService
    {
        private DoktorRepository doktorRepository;
        private DoktorValidator doktorValidator;

        public DoktorService()
        {
            doktorRepository = new DoktorRepository();
            doktorValidator = new DoktorValidator(doktorRepository, new BransRepository());
        }

        // Tüm doktorları getirir (DataGridView ve ComboBox için).
        public List<Doktor> Listele()
        {
            return doktorRepository.Listele();
        }

        // Verilen branştaki doktorları getirir. bransId 0 ise ("Hepsi" seçiliyse) tüm doktorları getirir.
        public List<Doktor> BransaGoreListele(int bransId)
        {
            if (bransId <= 0)
            {
                return doktorRepository.Listele();
            }
            return doktorRepository.BransaGoreListele(bransId);
        }

        // Adında veya soyadında aranan metin geçen doktorları getirir. Metin boşsa hepsini getirir.
        public List<Doktor> Ara(string aranan)
        {
            if (string.IsNullOrWhiteSpace(aranan))
            {
                return doktorRepository.Listele();
            }
            return doktorRepository.Ara(aranan.Trim());
        }

        // Id'si verilen doktoru getirir; bulunamazsa null döner.
        public Doktor? Getir(int id)
        {
            return doktorRepository.Getir(id);
        }

        // Son Ekle/Guncelle işleminde hatalı bulunan ilk alanın adı (form odaklanmak için kullanır).
        public string HataliAlan
        {
            get { return doktorValidator.HataliAlan; }
        }

        // Doktoru ekler. Başarılıysa "" döner, değilse ekranda gösterilecek hata mesajını döner.
        public string Ekle(Doktor doktor)
        {
            string hata = doktorValidator.Dogrula(doktor);
            if (hata != "")
            {
                return hata;
            }

            doktorRepository.Ekle(doktor);
            return "";
        }

        // Doktoru günceller. Başarılıysa "" döner, değilse hata mesajını döner.
        public string Guncelle(Doktor doktor)
        {
            string hata = doktorValidator.GuncellemeDogrula(doktor);
            if (hata != "")
            {
                return hata;
            }

            doktorRepository.Guncelle(doktor);
            return "";
        }

        // Doktoru siler. Başarılıysa "" döner, değilse hata mesajını döner (örn. randevusu varsa).
        public string Sil(int id)
        {
            string hata = doktorValidator.SilmeDogrula(id);
            if (hata != "")
            {
                return hata;
            }

            doktorRepository.Sil(id);
            return "";
        }
    }
}
