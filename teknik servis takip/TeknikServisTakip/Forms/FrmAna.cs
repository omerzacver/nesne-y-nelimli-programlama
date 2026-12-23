using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    /// <summary>Ana ekran: diğer ekranlara geçiş ve durumlara göre iş emri sayıları (dashboard).</summary>
    public partial class FrmAna : Form
    {
        public FrmAna()
        {
            InitializeComponent();
        }

        private void FrmAna_Load(object sender, EventArgs e)
        {
            EkraniYenile();
        }

        private void btnMusteri_Click(object sender, EventArgs e)
        {
            using var form = new FrmMusteri();
            form.ShowDialog(this);
            EkraniYenile();
        }

        private void btnIsEmri_Click(object sender, EventArgs e)
        {
            using var form = new FrmIsEmri();
            form.ShowDialog(this);
            EkraniYenile();
        }

        private void btnTakip_Click(object sender, EventArgs e)
        {
            using var form = new FrmTakip();
            form.ShowDialog(this);
            EkraniYenile();
        }

        private void EkraniYenile()
        {
            try
            {
                Dictionary<IsEmriDurumu, int> sayilar = Veritabani.DurumSayilariniGetir();
                lblToplamSayi.Text = sayilar.Values.Sum().ToString();
                lblBekliyorSayi.Text = sayilar[IsEmriDurumu.Bekliyor].ToString();
                lblInceleniyorSayi.Text = sayilar[IsEmriDurumu.Inceleniyor].ToString();
                lblParcaSayi.Text = sayilar[IsEmriDurumu.ParcaBekliyor].ToString();
                lblTamamlandiSayi.Text = sayilar[IsEmriDurumu.Tamamlandi].ToString();

                // Polimorfizm: aynı BilgiGetir() çağrısı, nesnenin gerçek türüne göre
                // Bilgisayar, Telefon veya Tablet sınıfındaki metodu çalıştırır.
                List<Cihaz> cihazlar = Veritabani.CihazlariGetir();
                lstCihazlar.Items.Clear();
                foreach (Cihaz cihaz in cihazlar)
                    lstCihazlar.Items.Add(cihaz.BilgiGetir());
            }
            catch (VeritabaniException hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }
    }
}
