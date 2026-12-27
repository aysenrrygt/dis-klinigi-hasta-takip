using DisKlinigi.Models;
using DisKlinigi.Repositories;
using DisKlinigi.Validators;

namespace DisKlinigi.Services
{
    // Formun hasta işlemleri için konuştuğu tek sınıf.
    // Kaydetmeden/silmeden önce HastaValidator'a kontrol ettirir, sorun yoksa HastaRepository'yi çağırır.
    public class HastaService
    {
        private HastaRepository hastaRepository;
        private HastaValidator hastaValidator;

        public HastaService()
        {
            hastaRepository = new HastaRepository();
            hastaValidator = new HastaValidator(hastaRepository);
        }

        // Tüm hastaları getirir (DataGridView'de göstermek için).
        public List<Hasta> Listele()
        {
            return hastaRepository.Listele();
        }

        // Adında veya soyadında aranan metin geçen hastaları getirir. Metin boşsa hepsini getirir.
        public List<Hasta> Ara(string aranan)
        {
            if (string.IsNullOrWhiteSpace(aranan))
            {
                return hastaRepository.Listele();
            }
            return hastaRepository.Ara(aranan.Trim());
        }

        // Id'si verilen hastayı getirir; bulunamazsa null döner.
        public Hasta? Getir(int id)
        {
            return hastaRepository.Getir(id);
        }

        // Son Ekle/Guncelle işleminde hatalı bulunan ilk alanın adı (form odaklanmak için kullanır).
        public string HataliAlan
        {
            get { return hastaValidator.HataliAlan; }
        }

        // Hastayı ekler. Başarılıysa "" döner, değilse ekranda gösterilecek hata mesajını döner.
        public string Ekle(Hasta hasta)
        {
            string hata = hastaValidator.Dogrula(hasta);
            if (hata != "")
            {
                return hata;
            }

            hastaRepository.Ekle(hasta);
            return "";
        }

        // Hastayı günceller. Başarılıysa "" döner, değilse hata mesajını döner.
        public string Guncelle(Hasta hasta)
        {
            string hata = hastaValidator.GuncellemeDogrula(hasta);
            if (hata != "")
            {
                return hata;
            }

            hastaRepository.Guncelle(hasta);
            return "";
        }

        // Hastayı siler. Başarılıysa "" döner, değilse hata mesajını döner (örn. randevusu varsa).
        public string Sil(int id)
        {
            string hata = hastaValidator.SilmeDogrula(id);
            if (hata != "")
            {
                return hata;
            }

            hastaRepository.Sil(id);
            return "";
        }
    }
}
