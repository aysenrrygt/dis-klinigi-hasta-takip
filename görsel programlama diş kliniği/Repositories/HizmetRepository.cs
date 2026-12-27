using MySql.Data.MySqlClient;
using DisKlinigi.Models;

namespace DisKlinigi.Repositories
{
    // "hizmetler" tablosuyla (fiyat listesi) ilgili tüm SQL işlemleri bu sınıftadır.
    // Formlar bu sınıfı doğrudan kullanmaz; sadece HizmetService üzerinden çağrılır.
    public class HizmetRepository
    {
        // Ortak SELECT kısmı: tablodaki tüm sütunlar.
        private const string SecimSql = "SELECT id, ad, kategori, fiyat, aktif FROM hizmetler ";

        // Tüm hizmetleri (aktif ve pasif) kategori ve ada göre sıralı getirir.
        public List<Hizmet> Listele()
        {
            string sql = SecimSql + "ORDER BY kategori, ad";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                baglanti.Open();
                return OkuyucudanListe(komut);
            }
        }

        // Adında aranan metin geçen hizmetleri getirir; kategori boş değilse sadece o kategoridekileri.
        // aranan: "" ise ada göre süzme yapılmaz. kategori: "" ise tüm kategoriler.
        public List<Hizmet> Ara(string aranan, string kategori)
        {
            // Tek sabit SQL: @kategori boş gelirse "(@kategori = '' OR ...)" kısmı her satır için doğru olur.
            // Arama metni AramaDeseni ile hazırlanır: % ve _ joker değil düz harf olarak aranır.
            string sql = SecimSql +
                         "WHERE ad LIKE @aranan AND (@kategori = '' OR kategori = @kategori) " +
                         "ORDER BY kategori, ad";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@aranan", AramaDeseni.Olustur(aranan));
                komut.Parameters.AddWithValue("@kategori", kategori);
                baglanti.Open();
                return OkuyucudanListe(komut);
            }
        }

        // Sadece aktif hizmetleri ada göre sıralı getirir (randevuya hizmet eklerken seçilebilecekler).
        public List<Hizmet> AktifleriListele()
        {
            string sql = SecimSql + "WHERE aktif = 1 ORDER BY ad";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                baglanti.Open();
                return OkuyucudanListe(komut);
            }
        }

        // Id'si verilen hizmeti getirir; bulunamazsa null döner.
        public Hizmet? Getir(int id)
        {
            string sql = SecimSql + "WHERE id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                baglanti.Open();
                using (var okuyucu = komut.ExecuteReader())
                {
                    if (okuyucu.Read())
                    {
                        return SatirdanHizmet(okuyucu);
                    }
                }
            }
            return null;
        }

        // Yeni hizmeti tabloya ekler.
        public void Ekle(Hizmet hizmet)
        {
            string sql = "INSERT INTO hizmetler (ad, kategori, fiyat, aktif) " +
                         "VALUES (@ad, @kategori, @fiyat, @aktif)";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@ad", hizmet.Ad);
                komut.Parameters.AddWithValue("@kategori", hizmet.Kategori);
                komut.Parameters.AddWithValue("@fiyat", hizmet.Fiyat);
                komut.Parameters.AddWithValue("@aktif", hizmet.Aktif);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Var olan hizmetin adını, kategorisini, fiyatını ve aktifliğini günceller.
        public void Guncelle(Hizmet hizmet)
        {
            string sql = "UPDATE hizmetler SET ad = @ad, kategori = @kategori, fiyat = @fiyat, " +
                         "aktif = @aktif WHERE id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@ad", hizmet.Ad);
                komut.Parameters.AddWithValue("@kategori", hizmet.Kategori);
                komut.Parameters.AddWithValue("@fiyat", hizmet.Fiyat);
                komut.Parameters.AddWithValue("@aktif", hizmet.Aktif);
                komut.Parameters.AddWithValue("@id", hizmet.Id);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Id'si verilen hizmeti siler.
        public void Sil(int id)
        {
            string sql = "DELETE FROM hizmetler WHERE id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Bu adla başka bir hizmet var mı? (haricId: güncellenen hizmetin kendisi sayılmasın diye)
        public bool AdVarMi(string ad, int haricId)
        {
            string sql = "SELECT COUNT(*) FROM hizmetler WHERE ad = @ad AND id <> @haricId";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@ad", ad);
                komut.Parameters.AddWithValue("@haricId", haricId);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
        }

        // Hizmet en az bir randevuda kullanılmış mı? (Kullanılmışsa silinmesine izin verilmeyecek.)
        public bool RandevudaKullanildiMi(int hizmetId)
        {
            string sql = "SELECT COUNT(*) FROM randevu_hizmetleri WHERE hizmet_id = @hizmetId";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@hizmetId", hizmetId);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
        }

        // Komutu çalıştırır ve gelen tüm satırları Hizmet listesine çevirir.
        private List<Hizmet> OkuyucudanListe(MySqlCommand komut)
        {
            List<Hizmet> hizmetler = new List<Hizmet>();
            using (var okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    hizmetler.Add(SatirdanHizmet(okuyucu));
                }
            }
            return hizmetler;
        }

        // Okuyucunun o anki satırını bir Hizmet nesnesine çevirir.
        private Hizmet SatirdanHizmet(MySqlDataReader okuyucu)
        {
            return new Hizmet
            {
                Id = okuyucu.GetInt32("id"),
                Ad = okuyucu.GetString("ad"),
                Kategori = okuyucu.GetString("kategori"),
                Fiyat = okuyucu.GetDecimal("fiyat"),
                Aktif = okuyucu.GetBoolean("aktif")
            };
        }
    }
}
