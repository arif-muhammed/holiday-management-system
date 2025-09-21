using System;
using System.Linq;
using System.Windows.Forms;
using TatilSitesi;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;


namespace TatilSitesiYonetimi
{
    public partial class FormOdeme : Form
    {
        private OdemeYonetici odemeYonetici = new OdemeYonetici();

        public FormOdeme()
        {
            InitializeComponent();
            this.Load += FormOdeme_Load;

            btnEkle.Click += btnEkle_Click;
            btnSil.Click += btnSil_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnListele.Click += btnListele_Click;
            lstOdemeler.SelectedIndexChanged += lstOdemeler_SelectedIndexChanged;
            btnRaporla.Click += btnRaporla_Click;

        }

        private void FormOdeme_Load(object sender, EventArgs e)
        {
            odemeYonetici.Yukle();

            cmbAy.Items.Clear();
            cmbAy.Items.Add("Bir ay seçin");
            cmbAy.Items.AddRange(new string[]
            {
                "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran",
                "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık"
            });
            cmbAy.SelectedIndex = 0;

            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDaireId.Text.Trim(), out int daireId))
            {
                MessageBox.Show("Geçerli bir Daire ID giriniz.");
                return;
            }

            if (cmbAy.SelectedIndex <= 0)
            {
                MessageBox.Show("Lütfen bir ay seçiniz.");
                return;
            }

            if (!decimal.TryParse(txtTutar.Text.Trim(), out decimal tutar) || tutar <= 0)
            {
                MessageBox.Show("Geçerli bir tutar giriniz.");
                return;
            }

            bool durum = chkOdenmeDurumu.Checked;

            odemeYonetici.Ekle(new Odeme(daireId, cmbAy.SelectedItem.ToString(), tutar, durum));
            odemeYonetici.Kaydet();
            Listele();
            Temizle();
            MessageBox.Show("Ödeme eklendi!");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDaireId.Text.Trim(), out int daireId))
            {
                MessageBox.Show("Lütfen silmek için geçerli bir Daire ID seçiniz.");
                return;
            }

            if (cmbAy.SelectedIndex <= 0)
            {
                MessageBox.Show("Lütfen silmek için geçerli bir ay seçiniz.");
                return;
            }

            var onay = MessageBox.Show("Bu ödemeyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.No) return;

            odemeYonetici.Sil(daireId, cmbAy.SelectedItem.ToString());
            odemeYonetici.Kaydet();
            Listele();
            Temizle();
            MessageBox.Show("Silme başarılı!");
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDaireId.Text.Trim(), out int daireId))
            {
                MessageBox.Show("Geçerli bir Daire ID giriniz.");
                return;
            }

            if (cmbAy.SelectedIndex <= 0)
            {
                MessageBox.Show("Lütfen bir ay seçiniz.");
                return;
            }

            if (!decimal.TryParse(txtTutar.Text.Trim(), out decimal tutar) || tutar <= 0)
            {
                MessageBox.Show("Geçerli bir tutar giriniz.");
                return;
            }

            bool durum = chkOdenmeDurumu.Checked;

            odemeYonetici.Sil(daireId, cmbAy.SelectedItem.ToString());
            odemeYonetici.Ekle(new Odeme(daireId, cmbAy.SelectedItem.ToString(), tutar, durum));
            odemeYonetici.Kaydet();
            Listele();
            Temizle();
            MessageBox.Show("Güncelleme başarılı!");
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            odemeYonetici.Yukle();  
            Listele();              
            Temizle();              
            MessageBox.Show("Liste güncellendi!");

        }


        private void Listele()
        {
            lstOdemeler.Items.Clear();
            foreach (var odeme in odemeYonetici.Listele())
            {
                lstOdemeler.Items.Add(
                    $"Daire: {odeme.DaireId}, Ay: {odeme.Ay}, Tutar: {odeme.Tutar}, Durum: {(odeme.OdenmeDurumu ? "Ödendi" : "Ödenmedi")}");
            }
        }


        private void btnRaporla_Click(object sender, EventArgs e)
        {
            string raporDosya = "Rapor.txt";
            List<string> satirlar = new List<string>();

            foreach (var odeme in odemeYonetici.Listele())
            {
                string raporSatiri = $"[RAPOR] Daire: {odeme.DaireId}, Ay: {odeme.Ay}, Tutar: {odeme.Tutar}, Durum: {(odeme.OdenmeDurumu ? "Ödendi" : "Ödenmedi")}";
                satirlar.Add(raporSatiri);
            }

            File.WriteAllLines(raporDosya, satirlar);

            if (File.Exists(raporDosya))
                Process.Start("explorer.exe", raporDosya);
            else
                MessageBox.Show("Rapor dosyası oluşturulamadı.");
        }



        private void Temizle()
        {
            txtDaireId.Text = "";
            txtTutar.Text = "";
            cmbAy.SelectedIndex = 0;
            chkOdenmeDurumu.Checked = false;
            lstOdemeler.ClearSelected();
        }

        private void lstOdemeler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstOdemeler.SelectedIndex == -1) return;

            var secilen = lstOdemeler.SelectedItem.ToString();

            try
            {
                int daireId = int.Parse(secilen.Split(',')[0].Split(':')[1].Trim());
                string ay = secilen.Split(',')[1].Split(':')[1].Trim();
                decimal tutar = decimal.Parse(secilen.Split(',')[2].Split(':')[1].Trim());
                string durumStr = secilen.Split(',')[3].Split(':')[1].Trim();
                bool durum = durumStr == "Ödendi";

                txtDaireId.Text = daireId.ToString();
                cmbAy.SelectedItem = ay;
                txtTutar.Text = tutar.ToString();
                chkOdenmeDurumu.Checked = durum;
            }
            catch
            {
                MessageBox.Show("Veri çözümleme hatası!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
