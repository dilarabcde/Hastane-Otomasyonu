namespace deneme2
{
    partial class hastaGiris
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
            this.lbl_kulAd = new System.Windows.Forms.Label();
            this.lbl_sifre = new System.Windows.Forms.Label();
            this.txt_kulAd = new System.Windows.Forms.TextBox();
            this.txt_sifre = new System.Windows.Forms.TextBox();
            this.btn_giris = new System.Windows.Forms.Button();
            this.btn_temizle = new System.Windows.Forms.Button();
            this.btn_girisekKaydol = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_kulAd
            // 
            this.lbl_kulAd.AutoSize = true;
            this.lbl_kulAd.Location = new System.Drawing.Point(498, 497);
            this.lbl_kulAd.Name = "lbl_kulAd";
            this.lbl_kulAd.Size = new System.Drawing.Size(136, 25);
            this.lbl_kulAd.TabIndex = 1;
            this.lbl_kulAd.Text = "Kullanıcı Adı:";
            // 
            // lbl_sifre
            // 
            this.lbl_sifre.AutoSize = true;
            this.lbl_sifre.Location = new System.Drawing.Point(498, 559);
            this.lbl_sifre.Name = "lbl_sifre";
            this.lbl_sifre.Size = new System.Drawing.Size(62, 25);
            this.lbl_sifre.TabIndex = 2;
            this.lbl_sifre.Text = "Şifre:";
            // 
            // txt_kulAd
            // 
            this.txt_kulAd.Location = new System.Drawing.Point(671, 491);
            this.txt_kulAd.Name = "txt_kulAd";
            this.txt_kulAd.Size = new System.Drawing.Size(158, 31);
            this.txt_kulAd.TabIndex = 3;
            // 
            // txt_sifre
            // 
            this.txt_sifre.Location = new System.Drawing.Point(671, 553);
            this.txt_sifre.Name = "txt_sifre";
            this.txt_sifre.Size = new System.Drawing.Size(158, 31);
            this.txt_sifre.TabIndex = 4;
            // 
            // btn_giris
            // 
            this.btn_giris.Location = new System.Drawing.Point(604, 617);
            this.btn_giris.Name = "btn_giris";
            this.btn_giris.Size = new System.Drawing.Size(113, 37);
            this.btn_giris.TabIndex = 5;
            this.btn_giris.Text = "Giriş Yap";
            this.btn_giris.UseVisualStyleBackColor = true;
            this.btn_giris.Click += new System.EventHandler(this.btn_giris_Click);
            // 
            // btn_temizle
            // 
            this.btn_temizle.Location = new System.Drawing.Point(604, 675);
            this.btn_temizle.Name = "btn_temizle";
            this.btn_temizle.Size = new System.Drawing.Size(113, 37);
            this.btn_temizle.TabIndex = 6;
            this.btn_temizle.Text = "Temizle";
            this.btn_temizle.UseVisualStyleBackColor = true;
            this.btn_temizle.Click += new System.EventHandler(this.btn_temizle_Click);
            // 
            // btn_girisekKaydol
            // 
            this.btn_girisekKaydol.Location = new System.Drawing.Point(604, 733);
            this.btn_girisekKaydol.Name = "btn_girisekKaydol";
            this.btn_girisekKaydol.Size = new System.Drawing.Size(113, 35);
            this.btn_girisekKaydol.TabIndex = 7;
            this.btn_girisekKaydol.Text = "Kayıt Ol";
            this.btn_girisekKaydol.UseVisualStyleBackColor = true;
            this.btn_girisekKaydol.Click += new System.EventHandler(this.btn_girisekKaydol_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::deneme2.Properties.Resources.pngtree_hospital_patient_vector_png_image_6883968;
            this.pictureBox1.Location = new System.Drawing.Point(468, 105);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(392, 323);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // hastaGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1330, 834);
            this.Controls.Add(this.btn_girisekKaydol);
            this.Controls.Add(this.btn_temizle);
            this.Controls.Add(this.btn_giris);
            this.Controls.Add(this.txt_sifre);
            this.Controls.Add(this.txt_kulAd);
            this.Controls.Add(this.lbl_sifre);
            this.Controls.Add(this.lbl_kulAd);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "hastaGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "hastaGiris";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbl_kulAd;
        private System.Windows.Forms.Label lbl_sifre;
        private System.Windows.Forms.TextBox txt_kulAd;
        private System.Windows.Forms.TextBox txt_sifre;
        private System.Windows.Forms.Button btn_giris;
        private System.Windows.Forms.Button btn_temizle;
        private System.Windows.Forms.Button btn_girisekKaydol;
    }
}