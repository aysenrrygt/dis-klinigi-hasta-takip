using System.Globalization;
using DisKlinigi.Models;
using DisKlinigi.Repositories;

namespace DisKlinigi.Validators
{
    // Hizmet (fiyat listesi kalemi) bilgilerinin kurallara uyup uymadığını kontrol eder.
    // Hata varsa Türkçe mesaj döner, hata yoksa boş metin ("") döner.
    public class HizmetValidator
    {
        private HizmetRepository hizmetRepository;

        // Son kontrolde hatalı bulunan ilk alanın adı (örn. "Fiyat"). Hata yoksa boştur.
        public string HataliAlan { get; private set; } = "";

        // Ad tekrarı ve "randevuda kullanılmış mı" kontrolleri için
        // Service kendi repository nesnesini buraya verir.
        public HizmetValidator(HizmetRepository hizmetRepository)
        {
            this.hizmetRepository = hizmetRepository;
        }

        // Ekleme ve güncellemeden önce çağrılır. Bulduğu tüm hataları alt alta yazar.
        // fiyatMetni Fiyat kutusundaki metindir; uygunsa sayıya çevrilip hizmet.Fiyat'a yazılır.
        public string Dogrula(Hizmet hizmet, string fiyatMetni)
        {
            List<string> hatalar = new List<string>();
            HataliAlan = "";

            // Ad: boş olmamalı, 100 karakteri geçmemeli ve başka bir hizmette kullanılmamalı.
            if (string.IsNullOrWhiteSpace(hizmet.Ad))
            {
                HataEkle(hatalar, "Hizmet adı boş bırakılamaz.", nameof(Hizmet.Ad));
            }
            else if (hizmet.Ad.Length > 100)
            {
                HataEkle(hatalar, "Hizmet adı en fazla 100 karakter olabilir.", nameof(Hizmet.Ad));
            }
            else if (hizmetRepository.AdVarMi(hizmet.Ad, hizmet.Id))
            {
                // Yeni hizmette Id = 0 olduğu için kimse hariç tutulmaz;
                // güncellemede hizmetin kendisi hariç tutulur.
                HataEkle(hatalar, "Bu adla kayıtlı başka bir hizmet var.", nameof(Hizmet.Ad));
            }

            // Kategori seçilmek zorunda ve sadece listedeki değerlerden biri olabilir.
            if (string.IsNullOrWhiteSpace(hizmet.Kategori))
            {
                HataEkle(hatalar, "Lütfen bir kategori seçin.", nameof(Hizmet.Kategori));
            }
            else if (!Hizmet.Kategoriler.Contains(hizmet.Kategori))
            {
                HataEkle(hatalar, "Kategori listedeki değerlerden biri olmalıdır.", nameof(Hizmet.Kategori));
            }

            // Fiyat: önce metnin biçimine bakılır (bkz. FiyatMetniniCevir), sonra sayı
            // 0'dan büyük ve DECIMAL(10,2) sütununa sığacak kadar mı diye kontrol edilir.
            decimal fiyat;
            if (string.IsNullOrWhiteSpace(fiyatMetni))
            {
                HataEkle(hatalar, "Fiyat boş bırakılamaz.", nameof(Hizmet.Fiyat));
            }
            else if (!FiyatMetniniCevir(fiyatMetni, out fiyat))
            {
                HataEkle(hatalar, "Fiyatı binlik ayracı kullanmadan yazın. Örnek: 1500 ya da 1500,50", nameof(Hizmet.Fiyat));
            }
            else
            {
                hizmet.Fiyat = fiyat;   // metin uygun: sayı modele yazılır, Repository bunu kaydeder
                if (hizmet.Fiyat <= 0)
                {
                    HataEkle(hatalar, "Fiyat 0'dan büyük olmalıdır.", nameof(Hizmet.Fiyat));
                }
                else if (hizmet.Fiyat > 99999999.99m)
                {
                    HataEkle(hatalar, "Fiyat en fazla 99.999.999,99 TL olabilir.", nameof(Hizmet.Fiyat));
                }
            }

            return string.Join("\n", hatalar);
        }

        // Güncellemeden önce çağrılır: listeden bir hizmet seçilmiş ve hizmet hâlâ kayıtlı olmalı, sonra normal kontroller yapılır.
        public string GuncellemeDogrula(Hizmet hizmet, string fiyatMetni)
        {
            if (hizmet.Id <= 0)
            {
                HataliAlan = "";
                return "Güncellemek için listeden bir hizmet seçin.";
            }
            // Kayıt ekranda seçiliyken başka bir yerden silinmiş olabilir.
            if (hizmetRepository.Getir(hizmet.Id) == null)
            {
                HataliAlan = "";
                return "Kayıt bulunamadı, listeyi yenileyin.\n" +
                       "Seçili hizmet başka bir yerden silinmiş olabilir.";
            }
            return Dogrula(hizmet, fiyatMetni);
        }

        // Silmeden önce çağrılır: hizmet seçilmiş mi, hâlâ kayıtlı mı ve bir randevuda kullanılmış mı?
        public string SilmeDogrula(int hizmetId)
        {
            HataliAlan = "";
            if (hizmetId <= 0)
            {
                return "Silmek için listeden bir hizmet seçin.";
            }
            if (hizmetRepository.Getir(hizmetId) == null)
            {
                return "Kayıt bulunamadı, listeyi yenileyin.\n" +
                       "Seçili hizmet başka bir yerden silinmiş olabilir.";
            }
            if (hizmetRepository.RandevudaKullanildiMi(hizmetId))
            {
                return "Bu hizmet randevularda kullanıldığı için silinemez.\n" +
                       "Bunun yerine hizmeti seçip \"Aktif\" işaretini kaldırarak pasif yapabilirsiniz; " +
                       "pasif hizmet yeni randevulara eklenemez.";
            }
            return "";
        }

        // Fiyat metnini kontrol eder ve sayıya çevirir. Kabul edilen biçim: yalnızca rakamlar, isteğe bağlı
        // tek bir ondalık ayracı (nokta ya da virgül, ikisi de olur) ve ayraçtan sonra 1 ya da 2 rakam.
        // Örnek: 1500, 1500,5, 1500.50. Binlik ayracı (1.500), ikinci ayraç, boşluk, harf, eksi işareti reddedilir;
        // ne kastedildiği tahmin edilmez. Bilgisayarın bölge ayarına bakılmaz, her Windows'ta aynı sonuç çıkar.
        private bool FiyatMetniniCevir(string metin, out decimal fiyat)
        {
            fiyat = 0;
            int ayracYeri = -1;   // ondalık ayracının metindeki yeri; ayraç yoksa -1
            for (int i = 0; i < metin.Length; i++)
            {
                char karakter = metin[i];
                if (karakter == '.' || karakter == ',')
                {
                    if (ayracYeri != -1)
                    {
                        return false;   // ikinci ayraç (örn. 1.500,50)
                    }
                    ayracYeri = i;
                }
                else if (karakter < '0' || karakter > '9')
                {
                    return false;   // rakam değil (boşluk, harf, eksi işareti...)
                }
            }

            string tamKisim = metin;
            string ondalikKisim = "";
            if (ayracYeri != -1)
            {
                tamKisim = metin.Substring(0, ayracYeri);
                ondalikKisim = metin.Substring(ayracYeri + 1);
                if (ondalikKisim.Length < 1 || ondalikKisim.Length > 2)
                {
                    return false;   // ayraçtan sonra 1 ya da 2 rakam olmalı (1.500 ve 1500, reddedilir)
                }
            }
            if (tamKisim.Length == 0)
            {
                return false;   // ayraçtan önce rakam yok (örn. ,50)
            }

            // Sayıya çevirirken ayracı hep noktaya çevirip InvariantCulture kullanırız;
            // böylece Türkçe Windows'ta nokta binlik ayracı sanılmaz.
            string sayiMetni = ayracYeri == -1 ? tamKisim : tamKisim + "." + ondalikKisim;
            return decimal.TryParse(sayiMetni, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out fiyat);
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
