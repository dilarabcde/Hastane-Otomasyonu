namespace deneme2
{
    partial class doktorgiris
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
            this.lbl_dokAd = new System.Windows.Forms.Label();
            this.lbl_dokSifre = new System.Windows.Forms.Label();
            this.txt_dokKulAd = new System.Windows.Forms.TextBox();
            this.txt_dokSifre = new System.Windows.Forms.TextBox();
            this.btn_dokGiris = new System.Windows.Forms.Button();
            this.btn_dokTemizle = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_dokAd
            // 
            this.lbl_dokAd.AutoSize = true;
            this.lbl_dokAd.Location = new System.Drawing.Point(507, 507);
            this.lbl_dokAd.Name = "lbl_dokAd";
            this.lbl_dokAd.Size = new System.Drawing.Size(136, 25);
            this.lbl_dokAd.TabIndex = 1;
            this.lbl_dokAd.Text = "Kullanıcı Adı:";
            // 
            // lbl_dokSifre
            // 
            this.lbl_dokSifre.AutoSize = true;
            this.lbl_dokSifre.Location = new System.Drawing.Point(507, 562);
            this.lbl_dokSifre.Name = "lbl_dokSifre";
            this.lbl_dokSifre.Size = new System.Drawing.Size(62, 25);
            this.lbl_dokSifre.TabIndex = 2;
            this.lbl_dokSifre.Text = "Şifre:";
            // 
            // txt_dokKulAd
            // 
            this.txt_dokKulAd.Location = new System.Drawing.Point(679, 501);
            this.txt_dokKulAd.Name = "txt_dokKulAd";
            this.txt_dokKulAd.Size = new System.Drawing.Size(166, 31);
            this.txt_dokKulAd.TabIndex = 3;
            this.txt_dokKulAd.TextChanged += new System.EventHandler(this.txt_dokKulAd_TextChanged);
            // 
            // txt_dokSifre
            // 
            this.txt_dokSifre.Location = new System.Drawing.Point(679, 556);
            this.txt_dokSifre.Name = "txt_dokSifre";
            this.txt_dokSifre.Size = new System.Drawing.Size(166, 31);
            this.txt_dokSifre.TabIndex = 4;
            // 
            // btn_dokGiris
            // 
            this.btn_dokGiris.Location = new System.Drawing.Point(602, 633);
            this.btn_dokGiris.Name = "btn_dokGiris";
            this.btn_dokGiris.Size = new System.Drawing.Size(139, 35);
            this.btn_dokGiris.TabIndex = 5;
            this.btn_dokGiris.Text = "Giriş";
            this.btn_dokGiris.UseVisualStyleBackColor = true;
            this.btn_dokGiris.Click += new System.EventHandler(this.btn_dokGiris_Click);
            // 
            // btn_dokTemizle
            // 
            this.btn_dokTemizle.Location = new System.Drawing.Point(602, 681);
            this.btn_dokTemizle.Name = "btn_dokTemizle";
            this.btn_dokTemizle.Size = new System.Drawing.Size(139, 35);
            this.btn_dokTemizle.TabIndex = 6;
            this.btn_dokTemizle.Text = "Temizle";
            this.btn_dokTemizle.UseVisualStyleBackColor = true;
            this.btn_dokTemizle.Click += new System.EventHandler(this.btn_dokTemizle_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::deneme2.Properties.Resources.pngtree_animated_doctor_image_png_image_20170447;
            this.pictureBox1.Location = new System.Drawing.Point(512, 123);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(333, 298);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // doktorgiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1355, 821);
            this.Controls.Add(this.btn_dokTemizle);
            this.Controls.Add(this.btn_dokGiris);
            this.Controls.Add(this.txt_dokSifre);
            this.Controls.Add(this.txt_dokKulAd);
            this.Controls.Add(this.lbl_dokSifre);
            this.Controls.Add(this.lbl_dokAd);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "doktorgiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "doktorgiris";
            this.Load += new System.EventHandler(this.doktorgiris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbl_dokAd;
        private System.Windows.Forms.Label lbl_dokSifre;
        private System.Windows.Forms.TextBox txt_dokKulAd;
        private System.Windows.Forms.TextBox txt_dokSifre;
        private System.Windows.Forms.Button btn_dokGiris;
        private System.Windows.Forms.Button btn_dokTemizle;
    }
}