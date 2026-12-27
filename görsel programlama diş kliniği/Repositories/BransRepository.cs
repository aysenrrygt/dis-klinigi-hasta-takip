using MySql.Data.MySqlClient;
using DisKlinigi.Models;

namespace DisKlinigi.Repositories
{
    // "branslar" tablosuyla ilgili SQL işlemleri bu sınıftadır.
    // Branş ekranı olmadığı için sadece listeleme (ComboBox'lar için) ve "kayıtlı mı" kontrolü vardır.
    public class BransRepository
    {
        // Tüm branşları ada göre sıralı getirir.
        public List<Brans> Listele()
        {
            List<Brans> branslar = new List<Brans>();
            string sql = "SELECT id, ad FROM branslar ORDER BY ad";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                baglanti.Open();
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        branslar.Add(new Brans
                        {
                            Id = okuyucu.GetInt32("id"),
                            Ad = okuyucu.GetString("ad")
                        });
                    }
                }
            }
            return branslar;
        }

        // Id'si verilen branş kayıtlı mı? (Doktor kaydedilirken branş arada silinmiş mi diye bakılır.)
        public bool VarMi(int id)
        {
            string sql = "SELECT COUNT(*) FROM branslar WHERE id = @id";

            using (var baglanti = Baglanti.Al())
            using (var komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
        }
    }
}
