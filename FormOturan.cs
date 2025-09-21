using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace TatilSitesi
{
    public partial class FormOturan : Form
    {
        private KisiYonetici kisiYonetici = new KisiYonetici();
        private MekanYonetici mekanYonetici = new MekanYonetici();
        private OturanYonetici oturanYonetici = new OturanYonetici();

        public FormOturan()
        {
            InitializeComponent();
            this.Load += FormOturan_Load;

            btnEkle.Click += btnEkle_Click;
            btnSil.Click += btnSil_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnListele.Click += btnListele_Click;
            btnRaporla.Click += btnRaporla_Click;
            lstKisiler.SelectedIndexChanged += lstKisiler_SelectedIndexChanged;
        }

        private void FormOturan_Load(object sender, EventArgs e)
        {
            mekanYonetici.Yukle();
            kisiYonetici.Yukle();

            cmbmekanId.Items.Clear();
            var mekanlar = mekanYonetici.Listele();

            if (mekanlar.Count == 0)
            {
                MessageBox.Show("Mekan bulunamadı. Önce mekan ekleyin.");
                return;
            }

            cmbmekanId.Items.Add("Bir mekan seçin");
            foreach (var m in mekanlar)
            {
                cmbmekanId.Items.Add(m.Id);
            }

            cmbmekanId.SelectedIndex = 0;
            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;

            if (kisiYonetici.Listele().Any(k => k.Id == id))
            {
                MessageBox.Show("Bu ID zaten kullanımda!");
                return;
            }

            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();

            if (string.IsNullOrWhiteSpace(ad) || ad.Any(char.IsDigit))
            {
                MessageBox.Show("Ad boş olamaz ve sayı içeremez.");
                return;
            }

            if (string.IsNullOrWhiteSpace(soyad) || soyad.Any(char.IsDigit))
            {
                MessageBox.Show("Soyad boş olamaz ve sayı içeremez.");
                return;
            }

            if (!int.TryParse(txtYas.Text, out int yas) || yas <= 0)
            {
                MessageBox.Show("Geçerli bir yaş giriniz.");
                return;
            }

            if (cmbmekanId.SelectedIndex <= 0 || !int.TryParse(cmbmekanId.SelectedItem.ToString(), out int mekanId))
            {
                MessageBox.Show("Lütfen geçerli bir mekan seçiniz.");
                return;
            }

            kisiYonetici.Ekle(new Kisi
            {
                Id = id,
                Ad = ad,
                Soyad = soyad,
                Yas = yas,
                MekanId = mekanId
            });

            kisiYonetici.Kaydet();
            Listele();
            Temizle();
            MessageBox.Show("Ekleme başarılı!");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;

            var onay = MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (onay == DialogResult.No) return;

            kisiYonetici.Sil(id);
            kisiYonetici.Kaydet();
            Listele();
            Temizle();
            MessageBox.Show("Silme başarılı!");
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;

            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();

            if (string.IsNullOrWhiteSpace(ad) || ad.Any(char.IsDigit))
            {
                MessageBox.Show("Ad boş olamaz ve sayı içeremez.");
                return;
            }

            if (string.IsNullOrWhiteSpace(soyad) || soyad.Any(char.IsDigit))
            {
                MessageBox.Show("Soyad boş olamaz ve sayı içeremez.");
                return;
            }

            if (!int.TryParse(txtYas.Text, out int yas) || yas <= 0)
            {
                MessageBox.Show("Geçerli bir yaş giriniz.");
                return;
            }

            if (cmbmekanId.SelectedIndex <= 0 || !int.TryParse(cmbmekanId.SelectedItem.ToString(), out int mekanId))
            {
                MessageBox.Show("Lütfen geçerli bir mekan seçiniz.");
                return;
            }

            kisiYonetici.Sil(id);
            kisiYonetici.Ekle(new Kisi
            {
                Id = id,
                Ad = ad,
                Soyad = soyad,
                Yas = yas,
                MekanId = mekanId
            });

            kisiYonetici.Kaydet();
            Listele();
            Temizle();
            MessageBox.Show("Güncelleme başarılı!");
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
            Temizle();
            MessageBox.Show("Liste güncellendi!");
        }

        private void btnRaporla_Click(object sender, EventArgs e)
        {
            string raporDosya = "Rapor_Oturan.txt";
            List<string> satirlar = new List<string>();

            foreach (var kisi in kisiYonetici.Listele())
            {
                satirlar.Add($"[RAPOR] ID: {kisi.Id}, Ad: {kisi.Ad}, Soyad: {kisi.Soyad}, Yaş: {kisi.Yas}, Mekan ID: {kisi.MekanId}");
            }

            File.WriteAllLines(raporDosya, satirlar);

            System.Diagnostics.Process.Start("notepad.exe", raporDosya);
        }


        private void Listele()
        {
            lstKisiler.Items.Clear();
            foreach (var k in kisiYonetici.Listele())
            {
                lstKisiler.Items.Add($"[{k.Id}] {k.Ad} {k.Soyad} - Yaş: {k.Yas} - Mekan ID: {k.MekanId}");
            }
        }

        private void Temizle()
        {
            txtId.Text = "";
            txtAd.Text = "";
            txtSoyad.Text = "";
            txtYas.Text = "";

            if (cmbmekanId.Items.Count > 0)
                cmbmekanId.SelectedIndex = 0;

            lstKisiler.ClearSelected();
        }

        private void lstKisiler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstKisiler.SelectedIndex == -1) return;

            string satir = lstKisiler.SelectedItem.ToString();

            try
            {
                int idBasla = satir.IndexOf('[') + 1;
                int idBitis = satir.IndexOf(']');
                int id = int.Parse(satir.Substring(idBasla, idBitis - idBasla));

                var kisi = kisiYonetici.Listele().FirstOrDefault(k => k.Id == id);
                if (kisi != null)
                {
                    txtId.Text = kisi.Id.ToString();
                    txtAd.Text = kisi.Ad;
                    txtSoyad.Text = kisi.Soyad;
                    txtYas.Text = kisi.Yas.ToString();

                    for (int i = 0; i < cmbmekanId.Items.Count; i++)
                    {
                        if (cmbmekanId.Items[i].ToString() == kisi.MekanId.ToString())
                        {
                            cmbmekanId.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
            catch
            {
                MessageBox.Show("Veri çözümleme hatası!");
            }
        }

        private void cmbmekanId_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
