using MySql.Data.MySqlClient;
using DisKlinigi.Models;

namespace DisKlinigi.Repositories
{
    // "randevular" tablosuyla ilgili tüm SQL işlemleri bu sınıftadır.
    // Listelerken hastalar ve doktorlar tablosuyla JOIN yapılır ki isimler de gelsin.
    public class RandevuRepository
    {
        // Ortak SELECT kısmı: randevu + hasta adı soyadı + doktor adı soyadı ve branşı + toplam tutar.
        // toplam_tutar: randevudaki hizmet satırlarının adet x birim fiyat toplamı (alt sorgu);
        // randevuda hiç hizmet yoksa SUM boş (NULL) döner, COALESCE bunu 0 yapar.
        private const string SecimSql =
            "SELECT r.id, r.hasta_id, r.doktor_id, r.randevu_tarihi, r.aciklama, r.durum, d.brans_id, " +
            "CONCAT(h.ad, ' ', h.soyad) AS hasta_ad_soyad, " +
            "CONCAT(d.ad, ' ', d.soyad) AS doktor_ad_soyad, " +
            "(SELECT COALESCE(SUM(rh.adet * rh.birim_fiyat), 0) FROM randevu_hizmetleri rh " +
            "WHERE rh.randevu_id = r.id) AS toplam_tutar " +
            "FROM randevular r " +
            "INNER JOIN hastalar h ON h.id = r.hasta_id " +
            "INNER JOIN doktorlar d ON d.id = r.doktor_id ";

        // Tüm randevuları tarihe göre sıralı getirir.
        public List<Randevu> Listele()
        {
            List<Randevu> randevular = new List<Randevu>();
            string sql = SecimSql + "ORDER BY r.randevu_tarihi";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                baglanti.Open();
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        randevular.Add(SatirdanRandevu(okuyucu));
                    }
                }
            }
            return randevular;
        }

        // Hasta adı/soyadı veya doktor adı/soyadı içinde aranan metin geçen randevuları getirir.
        // Arama metni AramaDeseni ile hazırlanır: % ve _ joker değil düz harf olarak aranır.
        public List<Randevu> Ara(string aranan)
        {
            List<Randevu> randevular = new List<Randevu>();
            string sql = SecimSql +
                         "WHERE CONCAT(h.ad, ' ', h.soyad) LIKE @aranan OR CONCAT(d.ad, ' ', d.soyad) LIKE @aranan " +
                         "ORDER BY r.randevu_tarihi";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@aranan", AramaDeseni.Olustur(aranan));
                baglanti.Open();
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        randevular.Add(SatirdanRandevu(okuyucu));
                    }
                }
            }
            return randevular;
        }

        // Id'si verilen randevuyu getirir; bulunamazsa null döner.
        public Randevu? Getir(int id)
        {
            string sql = SecimSql + "WHERE r.id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                baglanti.Open();
                using (var okuyucu = komut.ExecuteReader())
                {
                    if (okuyucu.Read())
                    {
                        return SatirdanRandevu(okuyucu);
                    }
                }
            }
            return null;
        }

        // Yeni randevuyu tabloya ekler.
        public void Ekle(Randevu randevu)
        {
            string sql = "INSERT INTO randevular (hasta_id, doktor_id, randevu_tarihi, aciklama, durum) " +
                         "VALUES (@hastaId, @doktorId, @randevuTarihi, @aciklama, @durum)";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@hastaId", randevu.HastaId);
                komut.Parameters.AddWithValue("@doktorId", randevu.DoktorId);
                komut.Parameters.AddWithValue("@randevuTarihi", randevu.RandevuTarihi);
                komut.Parameters.AddWithValue("@aciklama", randevu.Aciklama);
                komut.Parameters.AddWithValue("@durum", randevu.Durum);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Var olan randevunun bilgilerini günceller (hangi satır olduğu Id'den bulunur).
        public void Guncelle(Randevu randevu)
        {
            string sql = "UPDATE randevular SET hasta_id = @hastaId, doktor_id = @doktorId, " +
                         "randevu_tarihi = @randevuTarihi, aciklama = @aciklama, durum = @durum WHERE id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@hastaId", randevu.HastaId);
                komut.Parameters.AddWithValue("@doktorId", randevu.DoktorId);
                komut.Parameters.AddWithValue("@randevuTarihi", randevu.RandevuTarihi);
                komut.Parameters.AddWithValue("@aciklama", randevu.Aciklama);
                komut.Parameters.AddWithValue("@durum", randevu.Durum);
                komut.Parameters.AddWithValue("@id", randevu.Id);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Id'si verilen randevuyu siler.
        // Randevuya ait hizmet satırları (randevu_hizmetleri) veritabanında ON DELETE CASCADE ile
        // kendiliğinden silinir; burada ayrıca silmeye gerek yoktur.
        public void Sil(int id)
        {
            string sql = "DELETE FROM randevular WHERE id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Doktorun bu tarih ve saatte başka bir randevusu var mı?
        // İptal edilmiş randevular saati doldurmaz, bu yüzden sayılmaz.
        // haricId: güncellenen randevunun kendisi "dolu" sayılmasın diye hariç tutulur.
        public bool DoktorSaatiDoluMu(int doktorId, DateTime randevuTarihi, int haricId)
        {
            string sql = "SELECT COUNT(*) FROM randevular " +
                         "WHERE doktor_id = @doktorId AND randevu_tarihi = @randevuTarihi " +
                         "AND durum <> @iptal AND id <> @haricId";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@doktorId", doktorId);
                komut.Parameters.AddWithValue("@randevuTarihi", randevuTarihi);
                komut.Parameters.AddWithValue("@iptal", Randevu.DurumIptal);
                komut.Parameters.AddWithValue("@haricId", haricId);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
        }

        // Okuyucunun o anki satırını bir Randevu nesnesine çevirir.
        private Randevu SatirdanRandevu(MySqlDataReader okuyucu)
        {
            return new Randevu
            {
                Id = okuyucu.GetInt32("id"),
                HastaId = okuyucu.GetInt32("hasta_id"),
                DoktorId = okuyucu.GetInt32("doktor_id"),
                RandevuTarihi = okuyucu.GetDateTime("randevu_tarihi"),
                Aciklama = okuyucu.GetString("aciklama"),
                Durum = okuyucu.GetString("durum"),
                DoktorBransId = okuyucu.GetInt32("brans_id"),
                HastaAdSoyad = okuyucu.GetString("hasta_ad_soyad"),
                DoktorAdSoyad = okuyucu.GetString("doktor_ad_soyad"),
                ToplamTutar = okuyucu.GetDecimal("toplam_tutar")
            };
        }
    }
}
