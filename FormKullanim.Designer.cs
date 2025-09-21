namespace TatilSitesiYonetimi
{
    partial class FormKullanim
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblKullaniciTip = new System.Windows.Forms.Label();
            this.cmbKullaniciTip = new System.Windows.Forms.ComboBox();
            this.lblDaireId = new System.Windows.Forms.Label();
            this.txtDaireId = new System.Windows.Forms.TextBox();
            this.lblMekanTur = new System.Windows.Forms.Label();
            this.cmbMekanTur = new System.Windows.Forms.ComboBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.lstKayitlar = new System.Windows.Forms.ListBox();
            this.lstKayitlar.Items.Clear();

            this.lblKayitlar = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblKullaniciTip
            // 
            this.lblKullaniciTip.AutoSize = true;
            this.lblKullaniciTip.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKullaniciTip.Location = new System.Drawing.Point(37, 39);
            this.lblKullaniciTip.Name = "lblKullaniciTip";
            this.lblKullaniciTip.Size = new System.Drawing.Size(117, 25);
            this.lblKullaniciTip.TabIndex = 0;
            this.lblKullaniciTip.Text = "Kullanıcı Tipi :";
            // 
            // cmbKullaniciTip
            // 
            this.cmbKullaniciTip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKullaniciTip.Location = new System.Drawing.Point(168, 43);
            this.cmbKullaniciTip.Name = "cmbKullaniciTip";
            this.cmbKullaniciTip.Size = new System.Drawing.Size(150, 24);
            this.cmbKullaniciTip.TabIndex = 1;
            this.cmbKullaniciTip.SelectedIndexChanged += new System.EventHandler(this.cmbKullaniciTip_SelectedIndexChanged);
            // 
            // lblDaireId
            // 
            this.lblDaireId.AutoSize = true;
            this.lblDaireId.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDaireId.Location = new System.Drawing.Point(37, 110);
            this.lblDaireId.Name = "lblDaireId";
            this.lblDaireId.Size = new System.Drawing.Size(85, 25);
            this.lblDaireId.TabIndex = 2;
            this.lblDaireId.Text = "Daire ID :";
            // 
            // txtDaireId
            // 
            this.txtDaireId.Location = new System.Drawing.Point(168, 114);
            this.txtDaireId.Name = "txtDaireId";
            this.txtDaireId.Size = new System.Drawing.Size(150, 22);
            this.txtDaireId.TabIndex = 3;
            // 
            // lblMekanTur
            // 
            this.lblMekanTur.AutoSize = true;
            this.lblMekanTur.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMekanTur.Location = new System.Drawing.Point(37, 184);
            this.lblMekanTur.Name = "lblMekanTur";
            this.lblMekanTur.Size = new System.Drawing.Size(114, 25);
            this.lblMekanTur.TabIndex = 4;
            this.lblMekanTur.Text = "Mekan Türü :";
            // 
            // cmbMekanTur
            // 
            this.cmbMekanTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMekanTur.Location = new System.Drawing.Point(168, 188);
            this.cmbMekanTur.Name = "cmbMekanTur";
            this.cmbMekanTur.Size = new System.Drawing.Size(150, 24);
            this.cmbMekanTur.TabIndex = 5;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKaydet.Location = new System.Drawing.Point(168, 285);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(100, 42);
            this.btnKaydet.TabIndex = 6;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // lstKayitlar
            // 
            this.lstKayitlar.FormattingEnabled = true;
            this.lstKayitlar.ItemHeight = 16;
            this.lstKayitlar.Location = new System.Drawing.Point(404, 110);
            this.lstKayitlar.Name = "lstKayitlar";
            this.lstKayitlar.Size = new System.Drawing.Size(334, 164);
            this.lstKayitlar.TabIndex = 8;
            // 
            // lblKayitlar
            // 
            this.lblKayitlar.AutoSize = true;
            this.lblKayitlar.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKayitlar.Location = new System.Drawing.Point(401, 73);
            this.lblKayitlar.Name = "lblKayitlar";
            this.lblKayitlar.Size = new System.Drawing.Size(78, 25);
            this.lblKayitlar.TabIndex = 7;
            this.lblKayitlar.Text = "Kayıtlar :";
            // 
            // FormKullanim
            // 
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(750, 391);
            this.Controls.Add(this.lblKullaniciTip);
            this.Controls.Add(this.cmbKullaniciTip);
            this.Controls.Add(this.lblDaireId);
            this.Controls.Add(this.txtDaireId);
            this.Controls.Add(this.lblMekanTur);
            this.Controls.Add(this.cmbMekanTur);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.lblKayitlar);
            this.Controls.Add(this.lstKayitlar);
            this.Name = "FormKullanim";
            this.Text = "FormKullanim";
            this.Load += new System.EventHandler(this.FormKullanim_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblKullaniciTip;
        private System.Windows.Forms.ComboBox cmbKullaniciTip;
        private System.Windows.Forms.Label lblDaireId;
        private System.Windows.Forms.TextBox txtDaireId;
        private System.Windows.Forms.Label lblMekanTur;
        private System.Windows.Forms.ComboBox cmbMekanTur;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Label lblKayitlar;
        private System.Windows.Forms.ListBox lstKayitlar;
    }
}
