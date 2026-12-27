using DisKlinigi.Models;
using DisKlinigi.Repositories;

namespace DisKlinigi.Validators
{
    // Doktor bilgilerinin kurallara uyup uymadığını kontrol eder.
    // Hata varsa Türkçe mesaj döner, hata yoksa boş metin ("") döner.
    public class DoktorValidator
    {
        private DoktorRepository doktorRepository;
        private BransRepository bransRepository;

        // Son kontrolde hatalı bulunan ilk alanın adı (örn. "BransId").
        // Form bu bilgiyle imleci ilgili kutuya götürür. Hata yoksa boştur.
        public string HataliAlan { get; private set; } = "";

        // Doktorun randevusu var mı, seçilen branş hâlâ kayıtlı mı diye bakmak için
        // Service repository nesnelerini buraya verir.
        public DoktorValidator(DoktorRepository doktorRepository, BransRepository bransRepository)
        {
            this.doktorRepository = doktorRepository;
            this.bransRepository = bransRepository;
        }

        // Ekleme ve güncellemeden önce çağrılır. Bulduğu tüm hataları alt alta yazar.
        public string Dogrula(Doktor doktor)
        {
            List<string> hatalar = new List<string>();
            HataliAlan = "";

            if (string.IsNullOrWhiteSpace(doktor.Ad))
            {
                HataEkle(hatalar, "Ad boş bırakılamaz.", nameof(Doktor.Ad));
            }
            else if (doktor.Ad.Length > 50)
            {
                HataEkle(hatalar, "Ad en fazla 50 karakter olabilir.", nameof(Doktor.Ad));
            }

            if (string.IsNullOrWhiteSpace(doktor.Soyad))
            {
                HataEkle(hatalar, "Soyad boş bırakılamaz.", nameof(Doktor.Soyad));
            }
            else if (doktor.Soyad.Length > 50)
            {
                HataEkle(hatalar, "Soyad en fazla 50 karakter olabilir.", nameof(Doktor.Soyad));
            }

            if (doktor.BransId <= 0)
            {
                HataEkle(hatalar, "Lütfen bir branş seçin.", nameof(Doktor.BransId));
            }
            else if (!bransRepository.VarMi(doktor.BransId))
            {
                // Listede görünen branş, ekran açıkken başka bir yerden silinmiş olabilir.
                HataEkle(hatalar, "Seçilen branş bulunamadı, silinmiş olabilir. " +
                    "Doktorlar ekranını yeniden açıp branşı tekrar seçin.", nameof(Doktor.BransId));
            }

            if (string.IsNullOrWhiteSpace(doktor.Telefon))
            {
                HataEkle(hatalar, "Telefon boş bırakılamaz.", nameof(Doktor.Telefon));
            }
            else if (!TelefonGecerliMi(doktor.Telefon))
            {
                HataEkle(hatalar, "Telefon 05XXXXXXXXX biçiminde, 11 haneli olmalıdır.", nameof(Doktor.Telefon));
            }

            return string.Join("\n", hatalar);
        }

        // Güncellemeden önce çağrılır: listeden bir doktor seçilmiş ve doktor hâlâ kayıtlı olmalı, sonra normal kontroller yapılır.
        public string GuncellemeDogrula(Doktor doktor)
        {
            if (doktor.Id <= 0)
            {
                HataliAlan = "";
                return "Güncellemek için listeden bir doktor seçin.";
            }
            // Kayıt ekranda seçiliyken başka bir yerden silinmiş olabilir.
            if (doktorRepository.Getir(doktor.Id) == null)
            {
                HataliAlan = "";
                return "Kayıt bulunamadı, listeyi yenileyin.\n" +
                       "Seçili doktor başka bir yerden silinmiş olabilir.";
            }
            return Dogrula(doktor);
        }

        // Silmeden önce çağrılır: doktor seçilmiş mi, hâlâ kayıtlı mı ve randevusu var mı?
        public string SilmeDogrula(int doktorId)
        {
            HataliAlan = "";
            if (doktorId <= 0)
            {
                return "Silmek için listeden bir doktor seçin.";
            }
            if (doktorRepository.Getir(doktorId) == null)
            {
                return "Kayıt bulunamadı, listeyi yenileyin.\n" +
                       "Seçili doktor başka bir yerden silinmiş olabilir.";
            }
            if (doktorRepository.RandevusuVarMi(doktorId))
            {
                return "Bu doktorun kayıtlı randevuları var, bu yüzden silinemez.\n" +
                       "Önce doktorun randevularını silin, sonra doktoru silebilirsiniz.";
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
