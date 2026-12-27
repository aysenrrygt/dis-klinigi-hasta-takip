using MySql.Data.MySqlClient;
using DisKlinigi.Models;

namespace DisKlinigi.Repositories
{
    // "hastalar" tablosuyla ilgili tüm SQL işlemleri bu sınıftadır.
    // Formlar bu sınıfı doğrudan kullanmaz; sadece HastaService üzerinden çağrılır.
    public class HastaRepository
    {
        // Tüm hastaları ada göre sıralı getirir.
        public List<Hasta> Listele()
        {
            List<Hasta> hastalar = new List<Hasta>();
            string sql = "SELECT id, tc_kimlik_no, ad, soyad, telefon, dogum_tarihi, cinsiyet, notlar " +
                         "FROM hastalar ORDER BY ad, soyad";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                baglanti.Open();
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        hastalar.Add(SatirdanHasta(okuyucu));
                    }
                }
            }
            return hastalar;
        }

        // Adı + soyadı içinde aranan metin geçen hastaları getirir (örn. "ay" -> "Ayşe Yılmaz").
        // Arama metni AramaDeseni ile hazırlanır: % ve _ joker değil düz harf olarak aranır.
        public List<Hasta> Ara(string aranan)
        {
            List<Hasta> hastalar = new List<Hasta>();
            string sql = "SELECT id, tc_kimlik_no, ad, soyad, telefon, dogum_tarihi, cinsiyet, notlar " +
                         "FROM hastalar WHERE CONCAT(ad, ' ', soyad) LIKE @aranan ORDER BY ad, soyad";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@aranan", AramaDeseni.Olustur(aranan));
                baglanti.Open();
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        hastalar.Add(SatirdanHasta(okuyucu));
                    }
                }
            }
            return hastalar;
        }

        // Id'si verilen hastayı getirir; bulunamazsa null döner.
        public Hasta? Getir(int id)
        {
            string sql = "SELECT id, tc_kimlik_no, ad, soyad, telefon, dogum_tarihi, cinsiyet, notlar " +
                         "FROM hastalar WHERE id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                baglanti.Open();
                using (var okuyucu = komut.ExecuteReader())
                {
                    if (okuyucu.Read())
                    {
                        return SatirdanHasta(okuyucu);
                    }
                }
            }
            return null;
        }

        // Yeni hastayı tabloya ekler.
        public void Ekle(Hasta hasta)
        {
            string sql = "INSERT INTO hastalar (tc_kimlik_no, ad, soyad, telefon, dogum_tarihi, cinsiyet, notlar) " +
                         "VALUES (@tc, @ad, @soyad, @telefon, @dogumTarihi, @cinsiyet, @notlar)";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@tc", hasta.TcKimlikNo);
                komut.Parameters.AddWithValue("@ad", hasta.Ad);
                komut.Parameters.AddWithValue("@soyad", hasta.Soyad);
                komut.Parameters.AddWithValue("@telefon", hasta.Telefon);
                komut.Parameters.AddWithValue("@dogumTarihi", hasta.DogumTarihi.Date);
                komut.Parameters.AddWithValue("@cinsiyet", hasta.Cinsiyet);
                komut.Parameters.AddWithValue("@notlar", hasta.Notlar);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Var olan hastanın bilgilerini günceller (hangi satır olduğu Id'den bulunur).
        public void Guncelle(Hasta hasta)
        {
            string sql = "UPDATE hastalar SET tc_kimlik_no = @tc, ad = @ad, soyad = @soyad, " +
                         "telefon = @telefon, dogum_tarihi = @dogumTarihi, cinsiyet = @cinsiyet, notlar = @notlar " +
                         "WHERE id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@tc", hasta.TcKimlikNo);
                komut.Parameters.AddWithValue("@ad", hasta.Ad);
                komut.Parameters.AddWithValue("@soyad", hasta.Soyad);
                komut.Parameters.AddWithValue("@telefon", hasta.Telefon);
                komut.Parameters.AddWithValue("@dogumTarihi", hasta.DogumTarihi.Date);
                komut.Parameters.AddWithValue("@cinsiyet", hasta.Cinsiyet);
                komut.Parameters.AddWithValue("@notlar", hasta.Notlar);
                komut.Parameters.AddWithValue("@id", hasta.Id);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Id'si verilen hastayı siler.
        public void Sil(int id)
        {
            string sql = "DELETE FROM hastalar WHERE id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Bu TC numarası başka bir hastada kayıtlı mı? (haricId: güncellenen hastanın kendisi sayılmasın diye)
        public bool TcVarMi(string tcKimlikNo, int haricId)
        {
            string sql = "SELECT COUNT(*) FROM hastalar WHERE tc_kimlik_no = @tc AND id <> @haricId";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@tc", tcKimlikNo);
                komut.Parameters.AddWithValue("@haricId", haricId);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
        }

        // Hastanın en az bir randevusu var mı? (Varsa silinmesine izin verilmeyecek.)
        public bool RandevusuVarMi(int hastaId)
        {
            string sql = "SELECT COUNT(*) FROM randevular WHERE hasta_id = @hastaId";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@hastaId", hastaId);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
        }

        // Okuyucunun o anki satırını bir Hasta nesnesine çevirir.
        private Hasta SatirdanHasta(MySqlDataReader okuyucu)
        {
            return new Hasta
            {
                Id = okuyucu.GetInt32("id"),
                TcKimlikNo = okuyucu.GetString("tc_kimlik_no"),
                Ad = okuyucu.GetString("ad"),
                Soyad = okuyucu.GetString("soyad"),
                Telefon = okuyucu.GetString("telefon"),
                DogumTarihi = okuyucu.GetDateTime("dogum_tarihi"),
                Cinsiyet = okuyucu.GetString("cinsiyet"),
                Notlar = okuyucu.GetString("notlar")
            };
        }
    }
}
