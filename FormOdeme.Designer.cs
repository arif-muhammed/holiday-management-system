namespace TatilSitesiYonetimi
{
    partial class FormOdeme
    {
        private System.ComponentModel.IContainer components = null;

       
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblDaireId = new System.Windows.Forms.Label();
            this.txtDaireId = new System.Windows.Forms.TextBox();
            this.lblAy = new System.Windows.Forms.Label();
            this.cmbAy = new System.Windows.Forms.ComboBox();
            this.lblTutar = new System.Windows.Forms.Label();
            this.txtTutar = new System.Windows.Forms.TextBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.chkOdenmeDurumu = new System.Windows.Forms.CheckBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.lstOdemeler = new System.Windows.Forms.ListBox();
            this.btnRaporla = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblDaireId
            // 
            this.lblDaireId.AutoSize = true;
            this.lblDaireId.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDaireId.Location = new System.Drawing.Point(43, 49);
            this.lblDaireId.Name = "lblDaireId";
            this.lblDaireId.Size = new System.Drawing.Size(85, 25);
            this.lblDaireId.TabIndex = 0;
            this.lblDaireId.Text = "Daire ID :\n";
            // 
            // txtDaireId
            // 
            this.txtDaireId.Location = new System.Drawing.Point(154, 49);
            this.txtDaireId.Name = "txtDaireId";
            this.txtDaireId.Size = new System.Drawing.Size(100, 22);
            this.txtDaireId.TabIndex = 1;
            // 
            // lblAy
            // 
            this.lblAy.AutoSize = true;
            this.lblAy.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAy.Location = new System.Drawing.Point(45, 111);
            this.lblAy.Name = "lblAy";
            this.lblAy.Size = new System.Drawing.Size(42, 25);
            this.lblAy.TabIndex = 2;
            this.lblAy.Text = "Ay :\n";
            // 
            // cmbAy
            // 
            this.cmbAy.FormattingEnabled = true;
            this.cmbAy.Location = new System.Drawing.Point(154, 115);
            this.cmbAy.Name = "cmbAy";
            this.cmbAy.Size = new System.Drawing.Size(121, 24);
            this.cmbAy.TabIndex = 3;
            // 
            // lblTutar
            // 
            this.lblTutar.AutoSize = true;
            this.lblTutar.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTutar.Location = new System.Drawing.Point(47, 177);
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.Size = new System.Drawing.Size(61, 25);
            this.lblTutar.TabIndex = 4;
            this.lblTutar.Text = "Tutar :\n";
            // 
            // txtTutar
            // 
            this.txtTutar.Location = new System.Drawing.Point(154, 177);
            this.txtTutar.Name = "txtTutar";
            this.txtTutar.Size = new System.Drawing.Size(100, 22);
            this.txtTutar.TabIndex = 5;
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDurum.Location = new System.Drawing.Point(49, 250);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(76, 25);
            this.lblDurum.TabIndex = 6;
            this.lblDurum.Text = "Durum :\n";
            // 
            // chkOdenmeDurumu
            // 
            this.chkOdenmeDurumu.AutoSize = true;
            this.chkOdenmeDurumu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOdenmeDurumu.Location = new System.Drawing.Point(154, 250);
            this.chkOdenmeDurumu.Name = "chkOdenmeDurumu";
            this.chkOdenmeDurumu.Size = new System.Drawing.Size(116, 24);
            this.chkOdenmeDurumu.TabIndex = 7;
            this.chkOdenmeDurumu.Text = "Ödendi mi?\n";
            this.chkOdenmeDurumu.UseVisualStyleBackColor = true;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(375, 92);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(75, 23);
            this.btnEkle.TabIndex = 8;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(474, 92);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(75, 23);
            this.btnSil.TabIndex = 9;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(568, 92);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(75, 23);
            this.btnGuncelle.TabIndex = 10;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnListele
            // 
            this.btnListele.Location = new System.Drawing.Point(666, 92);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(75, 23);
            this.btnListele.TabIndex = 11;
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            // 
            // lstOdemeler
            // 
            this.lstOdemeler.FormattingEnabled = true;
            this.lstOdemeler.ItemHeight = 16;
            this.lstOdemeler.Location = new System.Drawing.Point(375, 146);
            this.lstOdemeler.Name = "lstOdemeler";
            this.lstOdemeler.Size = new System.Drawing.Size(366, 180);
            this.lstOdemeler.TabIndex = 12;
            // 
            // btnRaporla
            // 
            this.btnRaporla.Location = new System.Drawing.Point(529, 362);
            this.btnRaporla.Name = "btnRaporla";
            this.btnRaporla.Size = new System.Drawing.Size(75, 32);
            this.btnRaporla.TabIndex = 13;
            this.btnRaporla.Text = "Raporla";
            this.btnRaporla.UseVisualStyleBackColor = true;
            // 
            // FormOdeme
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRaporla);
            this.Controls.Add(this.lstOdemeler);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.chkOdenmeDurumu);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.txtTutar);
            this.Controls.Add(this.lblTutar);
            this.Controls.Add(this.cmbAy);
            this.Controls.Add(this.lblAy);
            this.Controls.Add(this.txtDaireId);
            this.Controls.Add(this.lblDaireId);
            this.Name = "FormOdeme";
            this.Text = "FormOdeme";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDaireId;
        private System.Windows.Forms.TextBox txtDaireId;
        private System.Windows.Forms.Label lblAy;
        private System.Windows.Forms.ComboBox cmbAy;
        private System.Windows.Forms.Label lblTutar;
        private System.Windows.Forms.TextBox txtTutar;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.CheckBox chkOdenmeDurumu;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.ListBox lstOdemeler;
        private System.Windows.Forms.Button btnRaporla;
    }
}