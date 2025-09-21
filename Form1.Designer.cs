namespace TatilSitesiYonetimi
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnMekan = new System.Windows.Forms.Button();
            this.btnOturan = new System.Windows.Forms.Button();
            this.btnOdeme = new System.Windows.Forms.Button();
            this.btnKullanim = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnMekan
            // 
            this.btnMekan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMekan.Location = new System.Drawing.Point(283, 118);
            this.btnMekan.Name = "btnMekan";
            this.btnMekan.Size = new System.Drawing.Size(183, 34);
            this.btnMekan.TabIndex = 0;
            this.btnMekan.Text = "Mekan Yönetimi";
            this.btnMekan.UseVisualStyleBackColor = true;
            this.btnMekan.Click += new System.EventHandler(this.btnMekan_Click);
            // 
            // btnOturan
            // 
            this.btnOturan.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOturan.Location = new System.Drawing.Point(283, 186);
            this.btnOturan.Name = "btnOturan";
            this.btnOturan.Size = new System.Drawing.Size(183, 34);
            this.btnOturan.TabIndex = 1;
            this.btnOturan.Text = "Oturanlar";
            this.btnOturan.UseVisualStyleBackColor = true;
            this.btnOturan.Click += new System.EventHandler(this.btnOturan_Click);
            // 
            // btnOdeme
            // 
            this.btnOdeme.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOdeme.Location = new System.Drawing.Point(283, 258);
            this.btnOdeme.Name = "btnOdeme";
            this.btnOdeme.Size = new System.Drawing.Size(183, 34);
            this.btnOdeme.TabIndex = 0;
            this.btnOdeme.Text = "Ödeme Yönetimi";
            this.btnOdeme.UseVisualStyleBackColor = true;
            this.btnOdeme.Click += new System.EventHandler(this.btnOdeme_Click);
            // 
            // btnKullanim
            // 
            this.btnKullanim.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKullanim.Location = new System.Drawing.Point(283, 326);
            this.btnKullanim.Name = "btnKullanim";
            this.btnKullanim.Size = new System.Drawing.Size(183, 34);
            this.btnKullanim.TabIndex = 2;
            this.btnKullanim.Text = "Kullanım Formu";
            this.btnKullanim.UseVisualStyleBackColor = true;
            this.btnKullanim.Click += new System.EventHandler(this.btnKullanim_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(188, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(362, 54);
            this.label1.TabIndex = 3;
            this.label1.Text = "Tatil Sitesi Yönetimi";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnKullanim);
            this.Controls.Add(this.btnOdeme);
            this.Controls.Add(this.btnOturan);
            this.Controls.Add(this.btnMekan);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnMekan;
        private System.Windows.Forms.Button btnOturan;
        private System.Windows.Forms.Button btnOdeme;
        private System.Windows.Forms.Button btnKullanim;
        private System.Windows.Forms.Label label1;
    }
}

