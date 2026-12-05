using MySql.Data.MySqlClient;

namespace görsel_programlama_diş_kliniği
{
    public static class Baglanti
    {
        private static string cs =
            "Server=127.0.0.1;Port=3306;Database=dis_klinigi;Uid=root;Pwd=Klinik26!;";

        public static MySqlConnection Al()
        {
            return new MySqlConnection(cs);
        }
    }
}