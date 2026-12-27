using MySql.Data.MySqlClient;
using DisKlinigi.Models;

namespace DisKlinigi.Repositories
{
    // "randevu_hizmetleri" tablosuyla (bir randevuda yapılan hizmetler) ilgili tüm SQL işlemleri bu sınıftadır.
    // Formlar bu sınıfı doğrudan kullanmaz; sadece RandevuHizmetService üzerinden çağrılır.
    public class RandevuHizmetRepository
    {
        // Ortak SELECT kısmı: hizmet satırı + hizmetler tablosundan hizmetin adı.
        private const string SecimSql =
            "SELECT rh.id, rh.randevu_id, rh.hizmet_id, rh.adet, rh.birim_fiyat, h.ad AS hizmet_ad " +
            "FROM randevu_hizmetleri rh " +
            "INNER JOIN hizmetler h ON h.id = rh.hizmet_id ";

        // Bir randevunun hizmet satırlarını, hizmet adlarıyla birlikte (JOIN) getirir.
        public List<RandevuHizmeti> RandevuyaGoreListele(int randevuId)
        {
            string sql = SecimSql + "WHERE rh.randevu_id = @randevuId ORDER BY rh.id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@randevuId", randevuId);
                baglanti.Open();
                using (var okuyucu = komut.ExecuteReader())
                {
                    return OkuyucudanListe(okuyucu);
                }
            }
        }

        // Id'si verilen hizmet satırını getirir; bulunamazsa null döner.
        public RandevuHizmeti? Getir(int id)
        {
            string sql = SecimSql + "WHERE rh.id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                baglanti.Open();
                using (var okuyucu = komut.ExecuteReader())
                {
                    if (okuyucu.Read())
                    {
                        return SatirdanSatir(okuyucu);
                    }
                }
            }
            return null;
        }

        // Yeni hizmet satırını ekler. BirimFiyat, Service tarafından o anki fiyattan kopyalanmış olarak gelir.
        public void Ekle(RandevuHizmeti satir)
        {
            string sql = "INSERT INTO randevu_hizmetleri (randevu_id, hizmet_id, adet, birim_fiyat) " +
                         "VALUES (@randevuId, @hizmetId, @adet, @birimFiyat)";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@randevuId", satir.RandevuId);
                komut.Parameters.AddWithValue("@hizmetId", satir.HizmetId);
                komut.Parameters.AddWithValue("@adet", satir.Adet);
                komut.Parameters.AddWithValue("@birimFiyat", satir.BirimFiyat);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Id'si verilen hizmet satırını siler (randevudan hizmet çıkarma).
        public void Sil(int id)
        {
            string sql = "DELETE FROM randevu_hizmetleri WHERE id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Bu hizmet bu randevuya daha önce eklenmiş mi?
        public bool HizmetEkliMi(int randevuId, int hizmetId)
        {
            string sql = "SELECT COUNT(*) FROM randevu_hizmetleri " +
                         "WHERE randevu_id = @randevuId AND hizmet_id = @hizmetId";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@randevuId", randevuId);
                komut.Parameters.AddWithValue("@hizmetId", hizmetId);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
        }

        // Randevunun toplam tutarı: SUM(adet * birim_fiyat). Hizmeti yoksa 0.
        // Hiç satır yoksa SUM boş (NULL) döner; COALESCE bunu 0 yapar.
        public decimal ToplamTutar(int randevuId)
        {
            string sql = "SELECT COALESCE(SUM(adet * birim_fiyat), 0) FROM randevu_hizmetleri " +
                         "WHERE randevu_id = @randevuId";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@randevuId", randevuId);
                baglanti.Open();
                return Convert.ToDecimal(komut.ExecuteScalar());
            }
        }

        // Okuyucudaki tüm satırları sırayla RandevuHizmeti nesnelerine çevirip liste yapar.
        private List<RandevuHizmeti> OkuyucudanListe(MySqlDataReader okuyucu)
        {
            List<RandevuHizmeti> satirlar = new List<RandevuHizmeti>();
            while (okuyucu.Read())
            {
                satirlar.Add(SatirdanSatir(okuyucu));
            }
            return satirlar;
        }

        // Okuyucunun o anki satırını bir RandevuHizmeti nesnesine çevirir.
        private RandevuHizmeti SatirdanSatir(MySqlDataReader okuyucu)
        {
            return new RandevuHizmeti
            {
                Id = okuyucu.GetInt32("id"),
                RandevuId = okuyucu.GetInt32("randevu_id"),
                HizmetId = okuyucu.GetInt32("hizmet_id"),
                Adet = okuyucu.GetInt32("adet"),
                BirimFiyat = okuyucu.GetDecimal("birim_fiyat"),
                HizmetAd = okuyucu.GetString("hizmet_ad")
            };
        }
    }
}
