using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace TeknikServisTakip.Models
{
    /// <summary>
    /// SADECE EĞİTİM AMAÇLI: constructor ve finalizer (destructor) kavramını gösterir.
    /// </summary>
    public class YasamDongusuOrnegi
    {
        public YasamDongusuOrnegi()
        {
            Debug.WriteLine("[Constructor] YasamDongusuOrnegi oluşturuldu.");
        }

        // Finalizer (~SinifAdi):
        //  - Elle çağrılamaz; nesneye kimse erişemez hale gelince Garbage Collector çağırır.
        //  - NE ZAMAN çalışacağı, hatta program kapanmadan çalışıp çalışmayacağı GARANTİ DEĞİLDİR.
        //  - Bu yüzden veritabanı bağlantısı gibi kaynaklar burada kapatılmaz;
        //    onlar için IDisposable + using kullanılır (bkz. DataAccess/Veritabani.cs).
        ~YasamDongusuOrnegi()
        {
            Debug.WriteLine("[Finalizer] YasamDongusuOrnegi bellekten temizleniyor.");
        }

        public static void Goster()
        {
            NesneOlusturVeBirak();

            // Normal programda GC.Collect çağrılmaz. Burada sadece finalizer'ı görebilmek için zorluyoruz.
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        // Ayrı metot: metot bitince nesneye ulaşan referans kalmaz.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void NesneOlusturVeBirak()
        {
            _ = new YasamDongusuOrnegi();
        }
    }
}
