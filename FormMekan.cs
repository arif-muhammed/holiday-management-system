using System;
using System.Linq;
using System.Windows.Forms;

namespace TatilSitesi
{
    public partial class FormMekan : Form
    {
        private MekanYonetici mekanYonetici = new MekanYonetici();

        public FormMekan()
        {
            InitializeComponent();
        }

        private void FormMekan_Load(object sender, EventArgs e)
        {
            cmbTur.Items.Clear();
            cmbTur.Items.Add("Seçiniz...");
            cmbTur.Items.Add("Daire");
            cmbTur.Items.Add("Havuz");
            cmbTur.Items.Add("Fitness");
            cmbTur.SelectedIndex = 0;

            mekanYonetici.Yukle();
            Listele();
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbTur.SelectedIndex == 0)
            {
                MessageBox.Show("Lütfen bir mekan türü seçiniz.");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen geçerli bir sayı giriniz (ID alanı).");
                return;
            }

            bool idKullanildiMi = mekanYonetici.Listele().Any(m => m != null && m.Id == id);
            if (idKullanildiMi)
            {
                MessageBox.Show("Bu ID başka bir mekan için zaten kullanılıyor! Lütfen farklı bir ID giriniz.");
                return;
            }

            string ad = txtAd.Text;
            string konum = txtKonum.Text;

            if (string.IsNullOrWhiteSpace(ad) || ad.Any(char.IsDigit))
            {
                MessageBox.Show("Ad alanı boş olamaz ve sayı içeremez.");
                return;
            }

            if (string.IsNullOrWhiteSpace(konum) || konum.Any(char.IsDigit))
            {
                MessageBox.Show("Konum alanı boş olamaz ve sayı içeremez.");
                return;
            }

            string tur = cmbTur.SelectedItem.ToString();

            if (tur == "Daire")
            {
                if (!int.TryParse(txtOzellik1.Text, out int kat) || !int.TryParse(txtOzellik2.Text, out int kapi))
                {
                    MessageBox.Show("Lütfen geçerli bir sayı giriniz (Daire için Kat ve Kapı No).");
                    return;
                }

                mekanYonetici.Ekle(new Daire(id, ad, konum, kat, kapi));
            }
            else if (tur == "Havuz")
            {
                if (!double.TryParse(txtOzellik1.Text, out double derinlik) || !double.TryParse(txtOzellik2.Text, out double uzunluk))
                {
                    MessageBox.Show("Havuz için geçerli sayı giriniz (Derinlik ve Uzunluk).");
                    return;
                }

                mekanYonetici.Ekle(new Havuz(id, ad, konum, derinlik, uzunluk));
            }
            else if (tur == "Fitness")
            {
                if (!int.TryParse(txtOzellik1.Text, out int alet))
                {
                    MessageBox.Show("Fitness için geçerli alet sayısı giriniz.");
                    return;
                }

                bool klima = txtOzellik2.Text.ToLower() == "true" || txtOzellik2.Text.ToLower() == "var";
                mekanYonetici.Ekle(new Fitness(id, ad, konum, alet, klima));
            }

            mekanYonetici.Kaydet();
            Listele();
            Temizle();
            MessageBox.Show("Ekleme başarılı!");
        }


        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen silinecek mekanın ID'sini girin.");
                return;
            }

            mekanYonetici.Sil(id);
            mekanYonetici.Kaydet();
            Listele();
            Temizle();
            MessageBox.Show("Silme başarılı!");
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Geçerli bir ID girin.");
                return;
            }

            if (cmbTur.SelectedIndex == 0)
            {
                MessageBox.Show("Lütfen mekan türü seçiniz.");
                return;
            }

            string ad = txtAd.Text;
            string konum = txtKonum.Text;

            if (string.IsNullOrWhiteSpace(ad) || ad.Any(char.IsDigit))
            {
                MessageBox.Show("Ad alanı boş olamaz ve sayı içeremez.");
                return;
            }

            if (string.IsNullOrWhiteSpace(konum) || konum.Any(char.IsDigit))
            {
                MessageBox.Show("Konum alanı boş olamaz ve sayı içeremez.");
                return;
            }

            string tur = cmbTur.SelectedItem.ToString();

            Mekan yeniMekan = null;

            if (tur == "Daire")
            {
                if (!int.TryParse(txtOzellik1.Text, out int kat) || !int.TryParse(txtOzellik2.Text, out int kapi))
                {
                    MessageBox.Show("Kat ve Kapı için geçerli sayı girin.");
                    return;
                }

                yeniMekan = new Daire(id, ad, konum, kat, kapi);
            }
            else if (tur == "Havuz")
            {
                if (!double.TryParse(txtOzellik1.Text, out double derinlik) || !double.TryParse(txtOzellik2.Text, out double uzunluk))
                {
                    MessageBox.Show("Derinlik ve Uzunluk için sayı girin.");
                    return;
                }

                yeniMekan = new Havuz(id, ad, konum, derinlik, uzunluk);
            }
            else if (tur == "Fitness")
            {
                if (!int.TryParse(txtOzellik1.Text, out int alet))
                {
                    MessageBox.Show("Alet sayısı geçersiz.");
                    return;
                }

                bool klima = txtOzellik2.Text.ToLower() == "true" || txtOzellik2.Text.ToLower() == "var";
                yeniMekan = new Fitness(id, ad, konum, alet, klima);
            }

            if (yeniMekan != null)
            {
                mekanYonetici.Sil(id);
                mekanYonetici.Ekle(yeniMekan);
                mekanYonetici.Kaydet();
                Listele();
                Temizle();
                MessageBox.Show("Güncelleme başarılı!");
            }
        }


        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
            Temizle();
            MessageBox.Show("Liste güncellendi!");
        }

        private void Listele()
        {
            lstMekanlar.Items.Clear();
            foreach (var m in mekanYonetici.Listele())
            {
                if (m != null)
                    lstMekanlar.Items.Add(m.BilgiGoster());
            }
        }

        private void Temizle()
        {
            txtId.Text = "";
            txtAd.Text = "";
            txtKonum.Text = "";
            txtOzellik1.Text = "";
            txtOzellik2.Text = "";
            cmbTur.SelectedIndex = 0;
        }

        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tur = cmbTur.SelectedItem.ToString();

            if (tur == "Daire")
            {
                lblOzellik1.Text = "Kat :";
                lblOzellik2.Text = "Kapı :";
            }
            else if (tur == "Havuz")
            {
                lblOzellik1.Text = "Derinlik :";
                lblOzellik2.Text = "Uzunluk :";
            }
            else if (tur == "Fitness")
            {
                lblOzellik1.Text = "Alet Sayısı :";
                lblOzellik2.Text = "Klima (var/yok) :";
            }
        }

        private void lstMekanlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMekanlar.SelectedIndex == -1)
                return;

            string secilen = lstMekanlar.SelectedItem.ToString();

            string tur = "";
            if (secilen.StartsWith("[DAIRE]"))
                tur = "Daire";
            else if (secilen.StartsWith("[HAVUZ]"))
                tur = "Havuz";
            else if (secilen.StartsWith("[FITNESS]"))
                tur = "Fitness";
            else
                return;

            cmbTur.SelectedItem = tur;

            string[] parcalar = secilen.Split(new[] { '-', ',' }, StringSplitOptions.RemoveEmptyEntries);

            txtAd.Text = parcalar[0].Split(']')[1].Trim();
            txtId.Text = ExtractIdFromList(parcalar[0]);
            txtKonum.Text = parcalar[parcalar.Length - 1].Split(':')[1].Trim();

            if (tur == "Daire")
            {
                txtOzellik1.Text = parcalar[1].Split(':')[1].Trim();
                txtOzellik2.Text = parcalar[2].Split(':')[1].Trim();
            }
            else if (tur == "Havuz")
            {
                txtOzellik1.Text = parcalar[1].Split(':')[1].Trim();
                txtOzellik2.Text = parcalar[2].Split(':')[1].Trim();
            }
            else if (tur == "Fitness")
            {
                txtOzellik1.Text = parcalar[1].Split(':')[1].Trim();
                txtOzellik2.Text = parcalar[2].ToLower().Contains("true") || parcalar[2].ToLower().Contains("var") ? "true" : "false";
            }
        }

        private string ExtractIdFromList(string baslik)
        {
            foreach (var m in mekanYonetici.Listele())
            {
                if (m != null && m.BilgiGoster().StartsWith(baslik))
                    return m.Id.ToString();
            }
            return "";
        }
    }
}
