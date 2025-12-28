namespace deneme2
{
    partial class Sayfa1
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
            this.rb_hasta = new System.Windows.Forms.RadioButton();
            this.rb_doktor = new System.Windows.Forms.RadioButton();
            this.rb_sekreter = new System.Windows.Forms.RadioButton();
            this.rb_yonetici = new System.Windows.Forms.RadioButton();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // rb_hasta
            // 
            this.rb_hasta.AutoSize = true;
            this.rb_hasta.Location = new System.Drawing.Point(210, 467);
            this.rb_hasta.Name = "rb_hasta";
            this.rb_hasta.Size = new System.Drawing.Size(75, 28);
            this.rb_hasta.TabIndex = 4;
            this.rb_hasta.Text = "Hasta";
            this.rb_hasta.UseVisualStyleBackColor = true;
            this.rb_hasta.CheckedChanged += new System.EventHandler(this.rb_hasta_CheckedChanged);
            // 
            // rb_doktor
            // 
            this.rb_doktor.AutoSize = true;
            this.rb_doktor.Location = new System.Drawing.Point(480, 467);
            this.rb_doktor.Name = "rb_doktor";
            this.rb_doktor.Size = new System.Drawing.Size(82, 28);
            this.rb_doktor.TabIndex = 5;
            this.rb_doktor.Text = "Doktor";
            this.rb_doktor.UseVisualStyleBackColor = true;
            this.rb_doktor.CheckedChanged += new System.EventHandler(this.rb_doktor_CheckedChanged);
            // 
            // rb_sekreter
            // 
            this.rb_sekreter.AutoSize = true;
            this.rb_sekreter.Location = new System.Drawing.Point(760, 467);
            this.rb_sekreter.Name = "rb_sekreter";
            this.rb_sekreter.Size = new System.Drawing.Size(98, 28);
            this.rb_sekreter.TabIndex = 6;
            this.rb_sekreter.Text = "Sekreter";
            this.rb_sekreter.UseVisualStyleBackColor = true;
            this.rb_sekreter.CheckedChanged += new System.EventHandler(this.rb_sekreter_CheckedChanged);
            // 
            // rb_yonetici
            // 
            this.rb_yonetici.AutoSize = true;
            this.rb_yonetici.Location = new System.Drawing.Point(1033, 467);
            this.rb_yonetici.Name = "rb_yonetici";
            this.rb_yonetici.Size = new System.Drawing.Size(95, 28);
            this.rb_yonetici.TabIndex = 7;
            this.rb_yonetici.Text = "Yönetici";
            this.rb_yonetici.UseVisualStyleBackColor = true;
            this.rb_yonetici.CheckedChanged += new System.EventHandler(this.rb_yönetici_CheckedChanged);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::deneme2.Properties.Resources.pngtree_d_illustration_diligent_office_worker_3d_cartoon_character_office_worker_holding_png_image_13126382;
            this.pictureBox4.Location = new System.Drawing.Point(971, 182);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(275, 239);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 3;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Click += new System.EventHandler(this.pictureBox4_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::deneme2.Properties.Resources.gozluklu_sekreter_764310;
            this.pictureBox3.Location = new System.Drawing.Point(690, 182);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(275, 239);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 2;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::deneme2.Properties.Resources.pngtree_animated_doctor_image_png_image_20170447;
            this.pictureBox2.Location = new System.Drawing.Point(409, 182);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(275, 239);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::deneme2.Properties.Resources.pngtree_hospital_patient_vector_png_image_6883968;
            this.pictureBox1.Location = new System.Drawing.Point(128, 182);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(275, 239);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Sayfa1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1328, 821);
            this.Controls.Add(this.rb_yonetici);
            this.Controls.Add(this.rb_sekreter);
            this.Controls.Add(this.rb_doktor);
            this.Controls.Add(this.rb_hasta);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Name = "Sayfa1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HTS - Hoş Geldiniz";
            this.Load += new System.EventHandler(this.Sayfa1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.RadioButton rb_hasta;
        private System.Windows.Forms.RadioButton rb_doktor;
        private System.Windows.Forms.RadioButton rb_sekreter;
        private System.Windows.Forms.RadioButton rb_yonetici;
    }
}

