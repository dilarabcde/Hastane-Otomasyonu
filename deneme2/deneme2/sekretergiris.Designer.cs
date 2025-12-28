namespace deneme2
{
    partial class sekretergiris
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbl_sekAd = new System.Windows.Forms.Label();
            this.lbl_sekSifre = new System.Windows.Forms.Label();
            this.txt_sekAd = new System.Windows.Forms.TextBox();
            this.txt_sekSifre = new System.Windows.Forms.TextBox();
            this.btn_sekGiris = new System.Windows.Forms.Button();
            this.btn_sekTemizle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::deneme2.Properties.Resources.gozluklu_sekreter_764310;
            this.pictureBox1.Location = new System.Drawing.Point(503, 67);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(319, 304);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lbl_sekAd
            // 
            this.lbl_sekAd.AutoSize = true;
            this.lbl_sekAd.Location = new System.Drawing.Point(503, 444);
            this.lbl_sekAd.Name = "lbl_sekAd";
            this.lbl_sekAd.Size = new System.Drawing.Size(136, 25);
            this.lbl_sekAd.TabIndex = 1;
            this.lbl_sekAd.Text = "Kullanıcı Adı:";
            this.lbl_sekAd.Click += new System.EventHandler(this.lbl_sekAd_Click);
            // 
            // lbl_sekSifre
            // 
            this.lbl_sekSifre.AutoSize = true;
            this.lbl_sekSifre.Location = new System.Drawing.Point(503, 507);
            this.lbl_sekSifre.Name = "lbl_sekSifre";
            this.lbl_sekSifre.Size = new System.Drawing.Size(62, 25);
            this.lbl_sekSifre.TabIndex = 2;
            this.lbl_sekSifre.Text = "Şifre:";
            // 
            // txt_sekAd
            // 
            this.txt_sekAd.Location = new System.Drawing.Point(669, 444);
            this.txt_sekAd.Name = "txt_sekAd";
            this.txt_sekAd.Size = new System.Drawing.Size(153, 31);
            this.txt_sekAd.TabIndex = 3;
            // 
            // txt_sekSifre
            // 
            this.txt_sekSifre.Location = new System.Drawing.Point(669, 501);
            this.txt_sekSifre.Name = "txt_sekSifre";
            this.txt_sekSifre.Size = new System.Drawing.Size(153, 31);
            this.txt_sekSifre.TabIndex = 4;
            // 
            // btn_sekGiris
            // 
            this.btn_sekGiris.Location = new System.Drawing.Point(625, 571);
            this.btn_sekGiris.Name = "btn_sekGiris";
            this.btn_sekGiris.Size = new System.Drawing.Size(101, 33);
            this.btn_sekGiris.TabIndex = 5;
            this.btn_sekGiris.Text = "Giriş";
            this.btn_sekGiris.UseVisualStyleBackColor = true;
            this.btn_sekGiris.Click += new System.EventHandler(this.btn_sekGiris_Click);
            // 
            // btn_sekTemizle
            // 
            this.btn_sekTemizle.Location = new System.Drawing.Point(625, 626);
            this.btn_sekTemizle.Name = "btn_sekTemizle";
            this.btn_sekTemizle.Size = new System.Drawing.Size(101, 33);
            this.btn_sekTemizle.TabIndex = 6;
            this.btn_sekTemizle.Text = "Temizle";
            this.btn_sekTemizle.UseVisualStyleBackColor = true;
            this.btn_sekTemizle.Click += new System.EventHandler(this.btn_sekTemizle_Click);
            // 
            // sekretergiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1417, 839);
            this.Controls.Add(this.btn_sekTemizle);
            this.Controls.Add(this.btn_sekGiris);
            this.Controls.Add(this.txt_sekSifre);
            this.Controls.Add(this.txt_sekAd);
            this.Controls.Add(this.lbl_sekSifre);
            this.Controls.Add(this.lbl_sekAd);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "sekretergiris";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "sekreterekrani";
            this.Load += new System.EventHandler(this.sekretergiris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbl_sekAd;
        private System.Windows.Forms.Label lbl_sekSifre;
        private System.Windows.Forms.TextBox txt_sekAd;
        private System.Windows.Forms.TextBox txt_sekSifre;
        private System.Windows.Forms.Button btn_sekGiris;
        private System.Windows.Forms.Button btn_sekTemizle;
    }
}