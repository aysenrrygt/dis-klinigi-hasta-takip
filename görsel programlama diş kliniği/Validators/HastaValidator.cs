using DisKlinigi.Models;
using DisKlinigi.Repositories;

namespace DisKlinigi.Validators
{
    // Hasta bilgilerinin kurallara uyup uymadığını kontrol eder.
    // Hata varsa Türkçe mesaj döner, hata yoksa boş metin ("") döner.
    public class HastaValidator
    {
        private HastaRepository hastaRepository;

        // Son kontrolde hatalı bulunan ilk alanın adı (örn. "Telefon").
        // Form bu bilgiyle imleci ilgili kutuya götürür. Hata yoksa boştur.
        public string HataliAlan { get; private set; } = "";

        // Veritabanına bakması gereken kontroller için (TC tekrarı, randevu var mı)
        // Service kendi repository nesnesini buraya verir.
        public HastaValidator(HastaRepository hastaRepository)
        {
            this.hastaRepository = hastaRepository;
        }

        // Ekleme ve güncellemeden önce çağrılır. Bulduğu tüm hataları alt alta yazar.
        public string Dogrula(Hasta hasta)
        {
            List<string> hatalar = new List<string>();
            HataliAlan = "";

            // TC Kimlik No: boş olmamalı, 11 haneli olmalı, sadece rakam içermeli, 0 ile başlamamalı.
            if (string.IsNullOrWhiteSpace(hasta.TcKimlikNo))
            {
                HataEkle(hatalar, "TC Kimlik No boş bırakılamaz.", nameof(Hasta.TcKimlikNo));
            }
            else if (hasta.TcKimlikNo.Length != 11 || !SadeceRakamMi(hasta.TcKimlikNo) || hasta.TcKimlikNo[0] == '0')
            {
                HataEkle(hatalar, "TC Kimlik No 11 haneli olmalı, sadece rakam içermeli ve 0 ile başlamamalıdır.", nameof(Hasta.TcKimlikNo));
            }
            else if (hastaRepository.TcVarMi(hasta.TcKimlikNo, hasta.Id))
            {
                // Yeni hastada Id = 0 olduğu için kimse hariç tutulmaz;
                // güncellemede hastanın kendisi hariç tutulur.
                HataEkle(hatalar, "Bu TC Kimlik No ile kayıtlı başka bir hasta var.", nameof(Hasta.TcKimlikNo));
            }

            if (string.IsNullOrWhiteSpace(hasta.Ad))
            {
                HataEkle(hatalar, "Ad boş bırakılamaz.", nameof(Hasta.Ad));
            }
            else if (hasta.Ad.Length > 50)
            {
                HataEkle(hatalar, "Ad en fazla 50 karakter olabilir.", nameof(Hasta.Ad));
            }

            if (string.IsNullOrWhiteSpace(hasta.Soyad))
            {
                HataEkle(hatalar, "Soyad boş bırakılamaz.", nameof(Hasta.Soyad));
            }
            else if (hasta.Soyad.Length > 50)
            {
                HataEkle(hatalar, "Soyad en fazla 50 karakter olabilir.", nameof(Hasta.Soyad));
            }

            if (string.IsNullOrWhiteSpace(hasta.Telefon))
            {
                HataEkle(hatalar, "Telefon boş bırakılamaz.", nameof(Hasta.Telefon));
            }
            else if (!TelefonGecerliMi(hasta.Telefon))
            {
                HataEkle(hatalar, "Telefon 05XXXXXXXXX biçiminde, 11 haneli olmalıdır.", nameof(Hasta.Telefon));
            }

            // Doğum tarihi bugünden ileri ya da çok eski olamaz.
            if (hasta.DogumTarihi.Date > DateTime.Today)
            {
                HataEkle(hatalar, "Doğum tarihi bugünden sonra olamaz.", nameof(Hasta.DogumTarihi));
            }
            else if (hasta.DogumTarihi.Year < 1900)
            {
                HataEkle(hatalar, "Doğum tarihi 1900 yılından önce olamaz.", nameof(Hasta.DogumTarihi));
            }

            // Cinsiyet seçilmek zorunda ve sadece listedeki değerlerden biri olabilir.
            if (string.IsNullOrWhiteSpace(hasta.Cinsiyet))
            {
                HataEkle(hatalar, "Lütfen cinsiyet seçin.", nameof(Hasta.Cinsiyet));
            }
            else if (!Hasta.Cinsiyetler.Contains(hasta.Cinsiyet))
            {
                HataEkle(hatalar, "Cinsiyet Kadın, Erkek veya Belirtilmemiş olmalıdır.", nameof(Hasta.Cinsiyet));
            }

            // Notlar boş bırakılabilir; sadece uzunluğu sınırlıdır.
            // Notlar null gelirse boş metin sayılır (veritabanına da boş metin yazılır).
            if (hasta.Notlar == null)
            {
                hasta.Notlar = "";
            }
            if (hasta.Notlar.Length > 1000)
            {
                HataEkle(hatalar, "Hastalık bilgisi / notlar en fazla 1000 karakter olabilir.", nameof(Hasta.Notlar));
            }

            return string.Join("\n", hatalar);
        }

        // Güncellemeden önce çağrılır: listeden bir hasta seçilmiş ve hasta hâlâ kayıtlı olmalı, sonra normal kontroller yapılır.
        public string GuncellemeDogrula(Hasta hasta)
        {
            if (hasta.Id <= 0)
            {
                HataliAlan = "";
                return "Güncellemek için listeden bir hasta seçin.";
            }
            // Kayıt ekranda seçiliyken başka bir yerden silinmiş olabilir.
            if (hastaRepository.Getir(hasta.Id) == null)
            {
                HataliAlan = "";
                return "Kayıt bulunamadı, listeyi yenileyin.\n" +
                       "Seçili hasta başka bir yerden silinmiş olabilir.";
            }
            return Dogrula(hasta);
        }

        // Silmeden önce çağrılır: hasta seçilmiş mi, hâlâ kayıtlı mı ve randevusu var mı?
        public string SilmeDogrula(int hastaId)
        {
            HataliAlan = "";
            if (hastaId <= 0)
            {
                return "Silmek için listeden bir hasta seçin.";
            }
            if (hastaRepository.Getir(hastaId) == null)
            {
                return "Kayıt bulunamadı, listeyi yenileyin.\n" +
                       "Seçili hasta başka bir yerden silinmiş olabilir.";
            }
            if (hastaRepository.RandevusuVarMi(hastaId))
            {
                return "Bu hastanın kayıtlı randevuları var, bu yüzden silinemez.\n" +
                       "Önce hastanın randevularını silin, sonra hastayı silebilirsiniz.";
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

        // Metnin tamamı 0-9 rakamlarından mı oluşuyor?
        // char.IsDigit kullanılmaz: o, Arapça (١٢٣) veya tam genişlikli (１２３) rakamları da kabul eder.
        private bool SadeceRakamMi(string metin)
        {
            foreach (char karakter in metin)
            {
                if (karakter < '0' || karakter > '9')
                {
                    return false;
                }
            }
            return true;
        }

        // Telefon 11 haneli, sadece rakam ve "05" ile başlıyor mu?
        private bool TelefonGecerliMi(string telefon)
        {
            return telefon.Length == 11 && SadeceRakamMi(telefon) && telefon.StartsWith("05");
        }
    }
}
