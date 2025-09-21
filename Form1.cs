using System;
using System.Windows.Forms;
using TatilSitesi;

namespace TatilSitesiYonetimi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); 
        }

        private void btnMekan_Click(object sender, EventArgs e)
        {
            FormMekan fm = new FormMekan();
            fm.ShowDialog();
        }

        private void btnOturan_Click(object sender, EventArgs e)
        {
            FormOturan fo = new FormOturan();
            fo.ShowDialog();
        }

        private void btnOdeme_Click(object sender, EventArgs e)
        {
            FormOdeme form = new FormOdeme();
            form.ShowDialog();
        }

        private void btnKullanim_Click(object sender, EventArgs e)
        {
            FormKullanim kullanForm = new FormKullanim();
            kullanForm.ShowDialog(); 
        }
    }
}
