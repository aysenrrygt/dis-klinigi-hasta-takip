namespace DisKlinigi.Repositories
{
    // Arama kutusuna yazılan metni SQL'deki LIKE için hazırlar.
    // LIKE'ta % (herhangi bir metin) ve _ (tek karakter) joker sayılır; önlerine \ konunca düz harf gibi aranırlar.
    public static class AramaDeseni
    {
        // Örnek: "a%b" -> "%a\%b%". Baştaki ve sondaki % "metnin içinde geçsin" anlamındadır.
        public static string Olustur(string aranan)
        {
            string kacirilmis = aranan.Replace("\\", "\\\\")   // önce kaçış karakterinin (\) kendisi
                                      .Replace("%", "\\%")
                                      .Replace("_", "\\_");
            return "%" + kacirilmis + "%";
        }
    }
}
