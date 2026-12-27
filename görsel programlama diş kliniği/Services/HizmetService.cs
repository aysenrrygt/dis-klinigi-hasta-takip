using DisKlinigi.Models;
using DisKlinigi.Repositories;
using DisKlinigi.Validators;

namespace DisKlinigi.Services
{
    // Formların hizmet (fiyat listesi) işlemleri için konuştuğu tek sınıf.
    // Kaydetmeden/silmeden önce HizmetValidator'a kontrol ettirir, sorun yoksa HizmetRepository'yi çağırır.
    public class HizmetService
    {
        private HizmetRepository hizmetRepository;
        private HizmetValidator hizmetValidator;

        public HizmetService()
        {
            hizmetRepository = new HizmetRepository();
            hizmetValidator = new HizmetValidator(hizmetRepository);
        }

        // Tüm hizmetleri getirir.
        public List<Hizmet> Listele()
        {
            return hizmetRepository.Listele();
        }

        // Ada göre arar ve kategoriye göre süzer. aranan boşsa ada göre süzmez; kategori boşsa tüm kategoriler.
        public List<Hizmet> Ara(string aranan, string kategori)
        {
            // Boş ya da sadece boşluk olan arama metni "" kabul edilir; LIKE '%%' her satırı getirir.
            if (string.IsNullOrWhiteSpace(aranan))
            {
                aranan = "";
            }
            if (kategori == null)
            {
                kategori = "";
            }
            return hizmetRepository.Ara(aranan.Trim(), kategori);
        }

        // Sadece aktif hizmetleri getirir (randevu ekranındaki hizmet listesi için).
        public List<Hizmet> AktifleriListele()
        {
            return hizmetRepository.AktifleriListele();
        }

        // Id'si verilen hizmeti getirir; bulunamazsa null döner.
        public Hizmet? Getir(int id)
        {
            return hizmetRepository.Getir(id);
        }

        // Son Ekle/Guncelle işleminde hatalı bulunan ilk alanın adı (form odaklanmak için kullanır).
        public string HataliAlan
        {
            get { return hizmetValidator.HataliAlan; }
        }

        // Hizmeti ekler. fiyatMetni, Fiyat kutusuna yazılan metindir; Validator onu kontrol edip sayıya çevirir.
        // Başarılıysa "" döner, değilse ekranda gösterilecek hata mesajını döner.
        public string Ekle(Hizmet hizmet, string fiyatMetni)
        {
            string hata = hizmetValidator.Dogrula(hizmet, fiyatMetni);
            if (hata != "")
            {
                return hata;
            }

            hizmetRepository.Ekle(hizmet);
            return "";
        }

        // Hizmeti günceller (fiyatMetni Ekle'deki gibi). Başarılıysa "" döner, değilse hata mesajını döner.
        public string Guncelle(Hizmet hizmet, string fiyatMetni)
        {
            string hata = hizmetValidator.GuncellemeDogrula(hizmet, fiyatMetni);
            if (hata != "")
            {
                return hata;
            }

            hizmetRepository.Guncelle(hizmet);
            return "";
        }

        // Hizmeti siler. Başarılıysa "" döner, değilse hata mesajını döner (örn. randevuda kullanılmışsa).
        public string Sil(int id)
        {
            string hata = hizmetValidator.SilmeDogrula(id);
            if (hata != "")
            {
                return hata;
            }

            hizmetRepository.Sil(id);
            return "";
        }
    }
}
