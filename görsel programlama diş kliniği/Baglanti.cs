using System.Configuration;
using MySql.Data.MySqlClient;

namespace DisKlinigi
{
    // Veritabanı bağlantısını oluşturan yardımcı sınıf.
    // Bağlantı bilgisi koda yazılmaz; App.config dosyasındaki "DisKlinigi" kaydından okunur.
    public static class Baglanti
    {
        public static MySqlConnection Al()
        {
            ConnectionStringSettings? ayar = ConfigurationManager.ConnectionStrings["DisKlinigi"];

            if (ayar == null || string.IsNullOrWhiteSpace(ayar.ConnectionString))
            {
                throw new InvalidOperationException(
                    "Bağlantı bilgisi bulunamadı. App.config.ornek dosyasını App.config adıyla kopyalayıp " +
                    "kendi MySQL kullanıcı adı ve şifrenizi yazın.");
            }

            return new MySqlConnection(ayar.ConnectionString);
        }
    }
}
