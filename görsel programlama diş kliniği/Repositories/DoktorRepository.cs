using MySql.Data.MySqlClient;
using DisKlinigi.Models;

namespace DisKlinigi.Repositories
{
    // "doktorlar" tablosuyla ilgili tüm SQL işlemleri bu sınıftadır.
    // Formlar bu sınıfı doğrudan kullanmaz; sadece DoktorService üzerinden çağrılır.
    public class DoktorRepository
    {
        // Ortak SELECT kısmı: doktor bilgileri + branslar tablosundan branş adı (JOIN).
        private const string SecimSql =
            "SELECT d.id, d.ad, d.soyad, d.brans_id, b.ad AS brans_ad, d.telefon " +
            "FROM doktorlar d " +
            "INNER JOIN branslar b ON b.id = d.brans_id ";

        // Tüm doktorları ada göre sıralı getirir.
        public List<Doktor> Listele()
        {
            string sql = SecimSql + "ORDER BY d.ad, d.soyad";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                baglanti.Open();
                return OkuyucudanListe(komut);
            }
        }

        // Sadece verilen branştaki doktorları getirir (randevu ekranında branş seçilince).
        public List<Doktor> BransaGoreListele(int bransId)
        {
            string sql = SecimSql + "WHERE d.brans_id = @bransId ORDER BY d.ad, d.soyad";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@bransId", bransId);
                baglanti.Open();
                return OkuyucudanListe(komut);
            }
        }

        // Adı + soyadı içinde aranan metin geçen doktorları getirir.
        // Arama metni AramaDeseni ile hazırlanır: % ve _ joker değil düz harf olarak aranır.
        public List<Doktor> Ara(string aranan)
        {
            string sql = SecimSql + "WHERE CONCAT(d.ad, ' ', d.soyad) LIKE @aranan ORDER BY d.ad, d.soyad";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@aranan", AramaDeseni.Olustur(aranan));
                baglanti.Open();
                return OkuyucudanListe(komut);
            }
        }

        // Id'si verilen doktoru getirir; bulunamazsa null döner.
        public Doktor? Getir(int id)
        {
            string sql = SecimSql + "WHERE d.id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                baglanti.Open();
                using (var okuyucu = komut.ExecuteReader())
                {
                    if (okuyucu.Read())
                    {
                        return SatirdanDoktor(okuyucu);
                    }
                }
            }
            return null;
        }

        // Yeni doktoru tabloya ekler.
        public void Ekle(Doktor doktor)
        {
            string sql = "INSERT INTO doktorlar (ad, soyad, brans_id, telefon) " +
                         "VALUES (@ad, @soyad, @bransId, @telefon)";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@ad", doktor.Ad);
                komut.Parameters.AddWithValue("@soyad", doktor.Soyad);
                komut.Parameters.AddWithValue("@bransId", doktor.BransId);
                komut.Parameters.AddWithValue("@telefon", doktor.Telefon);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Var olan doktorun bilgilerini günceller (hangi satır olduğu Id'den bulunur).
        public void Guncelle(Doktor doktor)
        {
            string sql = "UPDATE doktorlar SET ad = @ad, soyad = @soyad, brans_id = @bransId, " +
                         "telefon = @telefon WHERE id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@ad", doktor.Ad);
                komut.Parameters.AddWithValue("@soyad", doktor.Soyad);
                komut.Parameters.AddWithValue("@bransId", doktor.BransId);
                komut.Parameters.AddWithValue("@telefon", doktor.Telefon);
                komut.Parameters.AddWithValue("@id", doktor.Id);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Id'si verilen doktoru siler.
        public void Sil(int id)
        {
            string sql = "DELETE FROM doktorlar WHERE id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Doktorun en az bir randevusu var mı? (Varsa silinmesine izin verilmeyecek.)
        public bool RandevusuVarMi(int doktorId)
        {
            string sql = "SELECT COUNT(*) FROM randevular WHERE doktor_id = @doktorId";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@doktorId", doktorId);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
        }

        // Komutu çalıştırır ve gelen tüm satırları Doktor listesine çevirir.
        private List<Doktor> OkuyucudanListe(MySqlCommand komut)
        {
            List<Doktor> doktorlar = new List<Doktor>();
            using (var okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    doktorlar.Add(SatirdanDoktor(okuyucu));
                }
            }
            return doktorlar;
        }

        // Okuyucunun o anki satırını bir Doktor nesnesine çevirir.
        private Doktor SatirdanDoktor(MySqlDataReader okuyucu)
        {
            return new Doktor
            {
                Id = okuyucu.GetInt32("id"),
                Ad = okuyucu.GetString("ad"),
                Soyad = okuyucu.GetString("soyad"),
                BransId = okuyucu.GetInt32("brans_id"),
                BransAd = okuyucu.GetString("brans_ad"),
                Telefon = okuyucu.GetString("telefon")
            };
        }
    }
}
