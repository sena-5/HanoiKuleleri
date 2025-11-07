namespace HanoiKuleleri3
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnBaslat = new System.Windows.Forms.Button();
            this.panelKule1 = new System.Windows.Forms.Panel();
            this.panelKule2 = new System.Windows.Forms.Panel();
            this.panelKule3 = new System.Windows.Forms.Panel();
            this.lblHamleSayisi = new System.Windows.Forms.Label();
            this.cmbDiskSayisi = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // btnBaslat
            // 
            this.btnBaslat.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnBaslat.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnBaslat.Location = new System.Drawing.Point(178, 43);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(135, 48);
            this.btnBaslat.TabIndex = 0;
            this.btnBaslat.Text = "Yeniden Başlat";
            this.btnBaslat.UseVisualStyleBackColor = false;
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click_1);
            // 
            // panelKule1
            // 
            this.panelKule1.Location = new System.Drawing.Point(30, 155);
            this.panelKule1.Name = "panelKule1";
            this.panelKule1.Size = new System.Drawing.Size(228, 251);
            this.panelKule1.TabIndex = 1;
            // 
            // panelKule2
            // 
            this.panelKule2.Location = new System.Drawing.Point(277, 155);
            this.panelKule2.Name = "panelKule2";
            this.panelKule2.Size = new System.Drawing.Size(224, 251);
            this.panelKule2.TabIndex = 2;
            // 
            // panelKule3
            // 
            this.panelKule3.Location = new System.Drawing.Point(524, 155);
            this.panelKule3.Name = "panelKule3";
            this.panelKule3.Size = new System.Drawing.Size(224, 251);
            this.panelKule3.TabIndex = 2;
            // 
            // lblHamleSayisi
            // 
            this.lblHamleSayisi.AutoSize = true;
            this.lblHamleSayisi.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblHamleSayisi.Location = new System.Drawing.Point(319, 70);
            this.lblHamleSayisi.Name = "lblHamleSayisi";
            this.lblHamleSayisi.Size = new System.Drawing.Size(100, 16);
            this.lblHamleSayisi.TabIndex = 4;
            this.lblHamleSayisi.Text = "Hamle Sayısı: 0";
            // 
            // cmbDiskSayisi
            // 
            this.cmbDiskSayisi.FormattingEnabled = true;
            this.cmbDiskSayisi.Location = new System.Drawing.Point(30, 67);
            this.cmbDiskSayisi.Name = "cmbDiskSayisi";
            this.cmbDiskSayisi.Size = new System.Drawing.Size(121, 24);
            this.cmbDiskSayisi.TabIndex = 5;
            this.cmbDiskSayisi.SelectedIndexChanged += new System.EventHandler(this.cmbDiskSayisi_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.panel1.Location = new System.Drawing.Point(70, 406);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(649, 31);
            this.panel1.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cmbDiskSayisi);
            this.Controls.Add(this.lblHamleSayisi);
            this.Controls.Add(this.panelKule2);
            this.Controls.Add(this.panelKule3);
            this.Controls.Add(this.panelKule1);
            this.Controls.Add(this.btnBaslat);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Panel panelKule1;
        private System.Windows.Forms.Panel panelKule2;
        private System.Windows.Forms.Panel panelKule3;
        private System.Windows.Forms.Label lblHamleSayisi;
        private System.Windows.Forms.ComboBox cmbDiskSayisi;
        private System.Windows.Forms.Panel panel1;
    }
}

