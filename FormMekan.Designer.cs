namespace TatilSitesi
{
    partial class FormMekan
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
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblKonum = new System.Windows.Forms.Label();
            this.txtKonum = new System.Windows.Forms.TextBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.lblOzellik1 = new System.Windows.Forms.Label();
            this.txtOzellik1 = new System.Windows.Forms.TextBox();
            this.lblOzellik2 = new System.Windows.Forms.Label();
            this.txtOzellik2 = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.lstMekanlar = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
           

            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId.Location = new System.Drawing.Point(61, 27);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(104, 28);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "Mekan ID :";
            


            this.txtId.Location = new System.Drawing.Point(225, 34);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 22);
            this.txtId.TabIndex = 1;
           

            this.lblAd.AutoSize = true;
            this.lblAd.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAd.Location = new System.Drawing.Point(61, 78);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(51, 28);
            this.lblAd.TabIndex = 2;
            this.lblAd.Text = "Adı :";
           

            this.txtAd.Location = new System.Drawing.Point(225, 85);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(100, 22);
            this.txtAd.TabIndex = 3;
           

            this.lblKonum.AutoSize = true;
            this.lblKonum.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKonum.Location = new System.Drawing.Point(61, 125);
            this.lblKonum.Name = "lblKonum";
            this.lblKonum.Size = new System.Drawing.Size(84, 28);
            this.lblKonum.TabIndex = 4;
            this.lblKonum.Text = "Konum :";
            

            this.txtKonum.Location = new System.Drawing.Point(225, 132);
            this.txtKonum.Name = "txtKonum";
            this.txtKonum.Size = new System.Drawing.Size(100, 22);
            this.txtKonum.TabIndex = 5;
            

            this.lblTur.AutoSize = true;
            this.lblTur.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTur.Location = new System.Drawing.Point(61, 196);
            this.lblTur.Name = "lblTur";
            this.lblTur.Size = new System.Drawing.Size(129, 28);
            this.lblTur.TabIndex = 6;
            this.lblTur.Text = "Mekan Türü : \n";
           

            this.cmbTur.FormattingEnabled = true;
            this.cmbTur.Location = new System.Drawing.Point(225, 203);
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.Size = new System.Drawing.Size(121, 24);
            this.cmbTur.TabIndex = 7;
            this.cmbTur.SelectedIndexChanged += new System.EventHandler(this.cmbTur_SelectedIndexChanged);
            

            this.lblOzellik1.AutoSize = true;
            this.lblOzellik1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOzellik1.Location = new System.Drawing.Point(61, 260);
            this.lblOzellik1.Name = "lblOzellik1";
            this.lblOzellik1.Size = new System.Drawing.Size(96, 28);
            this.lblOzellik1.TabIndex = 8;
            this.lblOzellik1.Text = "Özellik 1 :\n";
           
            this.txtOzellik1.Location = new System.Drawing.Point(225, 267);
            this.txtOzellik1.Name = "txtOzellik1";
            this.txtOzellik1.Size = new System.Drawing.Size(100, 22);
            this.txtOzellik1.TabIndex = 9;
            
            this.lblOzellik2.AutoSize = true;
            this.lblOzellik2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOzellik2.Location = new System.Drawing.Point(61, 321);
            this.lblOzellik2.Name = "lblOzellik2";
            this.lblOzellik2.Size = new System.Drawing.Size(96, 28);
            this.lblOzellik2.TabIndex = 10;
            this.lblOzellik2.Text = "Özellik 2 :\n";
           
            this.txtOzellik2.Location = new System.Drawing.Point(225, 328);
            this.txtOzellik2.Name = "txtOzellik2";
            this.txtOzellik2.Size = new System.Drawing.Size(100, 22);
            this.txtOzellik2.TabIndex = 11;
            
            this.btnEkle.Location = new System.Drawing.Point(404, 91);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(75, 23);
            this.btnEkle.TabIndex = 12;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
           
            this.btnSil.Location = new System.Drawing.Point(504, 91);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(75, 23);
            this.btnSil.TabIndex = 13;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            
            this.btnGuncelle.Location = new System.Drawing.Point(605, 91);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(75, 23);
            this.btnGuncelle.TabIndex = 14;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            
            this.btnListele.Location = new System.Drawing.Point(698, 91);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(75, 23);
            this.btnListele.TabIndex = 15;
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
           
            this.lstMekanlar.FormattingEnabled = true;
            this.lstMekanlar.ItemHeight = 16;
            this.lstMekanlar.Location = new System.Drawing.Point(404, 125);
            this.lstMekanlar.Name = "lstMekanlar";
            this.lstMekanlar.Size = new System.Drawing.Size(369, 164);
            this.lstMekanlar.TabIndex = 16;
            this.lstMekanlar.SelectedIndexChanged += new System.EventHandler(this.lstMekanlar_SelectedIndexChanged);
           
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lstMekanlar);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.txtOzellik2);
            this.Controls.Add(this.lblOzellik2);
            this.Controls.Add(this.txtOzellik1);
            this.Controls.Add(this.lblOzellik1);
            this.Controls.Add(this.cmbTur);
            this.Controls.Add(this.lblTur);
            this.Controls.Add(this.txtKonum);
            this.Controls.Add(this.lblKonum);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.lblId);
            this.Name = "FormMekan";
            this.Text = "FormMekan";
            this.Load += new System.EventHandler(this.FormMekan_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblKonum;
        private System.Windows.Forms.TextBox txtKonum;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Label lblOzellik1;
        private System.Windows.Forms.TextBox txtOzellik1;
        private System.Windows.Forms.Label lblOzellik2;
        private System.Windows.Forms.TextBox txtOzellik2;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.ListBox lstMekanlar;
    }
}