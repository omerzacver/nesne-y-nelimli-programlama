using System.Globalization;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    /// <summary>İş emirlerini listeleme, filtreleme, arama ve durum güncelleme ekranı.</summary>
    public partial class FrmTakip : Form
    {
        private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

        private List<IsEmri> _isEmirleri = new List<IsEmri>();

        public FrmTakip()
        {
            InitializeComponent();
        }

        private void FrmTakip_Load(object sender, EventArgs e)
        {
            cmbDurumFiltre.Items.Add("Tümü");
            foreach (IsEmriDurumu durum in Enum.GetValues<IsEmriDurumu>())
            {
                cmbDurumFiltre.Items.Add(durum.Metin());
                cmbYeniDurum.Items.Add(durum.Metin());
            }

            VerileriYukle();
            cmbDurumFiltre.SelectedIndex = 0;   // seçim değişince Listele() çalışır
        }

        private void cmbDurumFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            Listele();
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            Listele();
        }

        private void dgvIsEmirleri_SelectionChanged(object sender, EventArgs e)
        {
            SeciliEmriGoster();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            IsEmri emir = SeciliEmir();
            if (emir == null)
            {
                Mesaj.Uyari("Lütfen listeden bir iş emri seçin.");
                return;
            }

            try
            {
                // Kurallar IsEmri sınıfında kontrol edilir; uygun değilse hata fırlatır.
                emir.DurumDegistir((IsEmriDurumu)cmbYeniDurum.SelectedIndex, txtYapilanIslem.Text);
                Veritabani.IsEmriGuncelle(emir);

                VerileriYukle();
                Listele();
                Mesaj.Basarili($"{emir.Id} numaralı iş emri güncellendi: {emir.Durum.Metin()}");
            }
            catch (IsKuraliException hata)
            {
                Mesaj.Uyari(hata.Message);
            }
            catch (VeritabaniException hata)
            {
                Mesaj.Hata(hata.Message);
                VerileriYukle();   // kaydedilemeyen değişiklik ekranda kalmasın
                Listele();
            }
        }

        private void VerileriYukle()
        {
            try
            {
                _isEmirleri = Veritabani.IsEmirleriniGetir();
            }
            catch (VeritabaniException hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        // Durum filtresini ve arama kutusunu birlikte uygular.
        private void Listele()
        {
            IEnumerable<IsEmri> sonuc = _isEmirleri;

            if (cmbDurumFiltre.SelectedIndex > 0)
            {
                var durum = (IsEmriDurumu)(cmbDurumFiltre.SelectedIndex - 1);   // 0. sıra "Tümü"
                sonuc = sonuc.Where(emir => emir.Durum == durum);
            }

            string aranan = txtArama.Text.Trim();
            if (aranan != "")
            {
                sonuc = sonuc.Where(emir => Iceriyor(emir.Musteri.AdSoyad, aranan)
                                         || emir.Cihaz.SeriNo.Contains(aranan, StringComparison.OrdinalIgnoreCase));
            }

            dgvIsEmirleri.Rows.Clear();
            foreach (IsEmri emir in sonuc)
            {
                int satir = dgvIsEmirleri.Rows.Add(
                    emir.Id,
                    emir.Musteri.AdSoyad,
                    $"{emir.Cihaz.Marka} {emir.Cihaz.Model}",
                    emir.Cihaz.SeriNo,
                    emir.ArizaAciklamasi,
                    emir.Personel.AdSoyad,
                    emir.Durum.Metin(),
                    emir.TeslimTarihi.ToString("dd.MM.yyyy"),
                    emir.Ucret.ToString("N2", Turkce) + " TL",
                    emir.YapilanIslem);

                // Nesneyi satırda saklıyoruz; satır seçilince buradan geri alıyoruz.
                dgvIsEmirleri.Rows[satir].Tag = emir;
            }

            dgvIsEmirleri.ClearSelection();
            SeciliEmriGoster();
            lblKayitSayisi.Text = $"{dgvIsEmirleri.Rows.Count} kayıt";
        }

        private IsEmri SeciliEmir()
        {
            if (dgvIsEmirleri.SelectedRows.Count == 0)
                return null;
            return dgvIsEmirleri.SelectedRows[0].Tag as IsEmri;
        }

        private void SeciliEmriGoster()
        {
            IsEmri emir = SeciliEmir();
            btnGuncelle.Enabled = emir != null;

            if (emir == null)
            {
                lblSecili.Text = "Güncellemek için listeden bir iş emri seçin.";
                lblBakim.Text = "";
                cmbYeniDurum.SelectedIndex = -1;
                txtYapilanIslem.Clear();
                return;
            }

            lblSecili.Text = $"No {emir.Id} - {emir.Cihaz.BilgiGetir()}";
            // Interface kullanımı: cihazın türünü bilmeden bakım önerisini alabiliyoruz.
            lblBakim.Text = emir.Cihaz is IBakimYapilabilir bakim ? "Bakım: " + bakim.BakimOnerisi() : "";
            cmbYeniDurum.SelectedIndex = (int)emir.Durum;
            txtYapilanIslem.Text = emir.YapilanIslem;
        }

        // Türkçe kurallarına göre büyük/küçük harf ayırmadan arar ("irem" yazınca "İrem" bulunur).
        private static bool Iceriyor(string metin, string aranan)
        {
            return Turkce.CompareInfo.IndexOf(metin, aranan, CompareOptions.IgnoreCase) >= 0;
        }
    }
}
