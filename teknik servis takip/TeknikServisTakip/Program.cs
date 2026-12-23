using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Forms;
using TeknikServisTakip.Models;

namespace TeknikServisTakip
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

#if DEBUG
            // Constructor/finalizer gösterimi: sonucu Visual Studio'da Output penceresinde görünür.
            YasamDongusuOrnegi.Goster();
#endif

            try
            {
                Veritabani.Hazirla();
            }
            catch (VeritabaniException hata)
            {
                MessageBox.Show(hata.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FrmAna());
        }
    }
}
