namespace TeknikServisTakip.Forms
{
    /// <summary>Formların ortak mesaj kutuları.</summary>
    internal static class Mesaj
    {
        public static void Basarili(string metin)
        {
            MessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Uyari(string metin)
        {
            MessageBox.Show(metin, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Hata(string metin)
        {
            MessageBox.Show(metin, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
