using System;
using System.IO;
using System.Windows.Forms;

namespace TatilSitesiYonetimi
{
    public partial class FormKullanim : Form
    {
        public FormKullanim()
        {
            InitializeComponent();
        }

        private void FormKullanim_Load(object sender, EventArgs e)
        {
            cmbKullaniciTip.Items.Add("Site Sakini");
            cmbKullaniciTip.Items.Add("Misafir");
            cmbKullaniciTip.SelectedIndex = 0;

            cmbMekanTur.Items.Add("Havuz");
            cmbMekanTur.Items.Add("Fitness");
            cmbMekanTur.SelectedIndex = 0;

            AyarlaDaireIdGorunumu();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string kullaniciTip = cmbKullaniciTip.SelectedItem.ToString();
            string mekanTur = cmbMekanTur.SelectedItem.ToString();
            string daireId = txtDaireId.Text.Trim();

            string dosyaAdi = mekanTur == "Havuz" ? "HavuzKul.txt" : "Fitness.txt";
            string satir = "";
            string sonuc = "";

            if (kullaniciTip == "Site Sakini")
            {
                if (string.IsNullOrEmpty(daireId))
                {
                    MessageBox.Show("Daire ID boş olamaz.");
                    return;
                }

                bool borcuVar = BorcKontrol(daireId);

                sonuc = borcuVar ? "Kullandırılmadı" : "Kullandırıldı";
                satir = $"{DateTime.Now:yyyy-MM-dd HH:mm} - Site Sakini (Daire: {daireId}) - {mekanTur} - {sonuc}";
            }
            else 
            {
                satir = $"{DateTime.Now:yyyy-MM-dd HH:mm} - Misafir - {mekanTur} - Kullandırıldı";
            }

            File.AppendAllText(dosyaAdi, satir + Environment.NewLine);
            lstKayitlar.Items.Add(satir);

            MessageBox.Show("Kayıt başarıyla eklendi.");
        }

        private bool BorcKontrol(string daireId)
        {
            try
            {
                string[] satirlar = File.ReadAllLines("Odeme.txt");
                bool kayitBulundu = false;

                foreach (var satir in satirlar)
                {
                    string[] parcalar = satir.Split(';');
                    if (parcalar.Length >= 4 && parcalar[0] == daireId)
                    {
                        kayitBulundu = true;
                        bool odemeDurumu = bool.Parse(parcalar[3]);
                        if (!odemeDurumu)
                            return true; 
                    }
                }

                if (!kayitBulundu)
                {
                    MessageBox.Show("Bu daireye ait ödeme kaydı bulunamadı.");
                }

                return false; 
            }
            catch
            {
                MessageBox.Show("Odemeler.txt okunamadı veya format hatalı.");
                return false;
            }
        }


        private void cmbKullaniciTip_SelectedIndexChanged(object sender, EventArgs e)
        {
            AyarlaDaireIdGorunumu();
        }

        private void AyarlaDaireIdGorunumu()
        {
            bool isSakin = cmbKullaniciTip.SelectedItem.ToString() == "Site Sakini";
            txtDaireId.Enabled = isSakin;
            lblDaireId.Enabled = isSakin;
        }
    }
}
