namespace deneme2
{
    partial class labaratuar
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_rontgen = new System.Windows.Forms.Button();
            this.lbl_rontgen = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_temizle = new System.Windows.Forms.Button();
            this.btn_kaydet = new System.Windows.Forms.Button();
            this.lbl_aciklama = new System.Windows.Forms.Label();
            this.txt_aciklama = new System.Windows.Forms.TextBox();
            this.txt_sonuc = new System.Windows.Forms.TextBox();
            this.cmb_tahlil = new System.Windows.Forms.ComboBox();
            this.lbl_sonuc = new System.Windows.Forms.Label();
            this.lbl_sonucTahlil = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_tahlil = new System.Windows.Forms.TextBox();
            this.txt_adiSoyadi = new System.Windows.Forms.TextBox();
            this.txt_tc = new System.Windows.Forms.TextBox();
            this.lbl_tahlil = new System.Windows.Forms.Label();
            this.lbl_adSoyad = new System.Windows.Forms.Label();
            this.lbl_tc = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_rontgen);
            this.groupBox1.Controls.Add(this.lbl_rontgen);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.btn_temizle);
            this.groupBox1.Controls.Add(this.btn_kaydet);
            this.groupBox1.Controls.Add(this.lbl_aciklama);
            this.groupBox1.Controls.Add(this.txt_aciklama);
            this.groupBox1.Controls.Add(this.txt_sonuc);
            this.groupBox1.Controls.Add(this.cmb_tahlil);
            this.groupBox1.Controls.Add(this.lbl_sonuc);
            this.groupBox1.Controls.Add(this.lbl_sonucTahlil);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txt_tahlil);
            this.groupBox1.Controls.Add(this.txt_adiSoyadi);
            this.groupBox1.Controls.Add(this.txt_tc);
            this.groupBox1.Controls.Add(this.lbl_tahlil);
            this.groupBox1.Controls.Add(this.lbl_adSoyad);
            this.groupBox1.Controls.Add(this.lbl_tc);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Location = new System.Drawing.Point(41, 164);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1252, 635);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // btn_rontgen
            // 
            this.btn_rontgen.Location = new System.Drawing.Point(780, 575);
            this.btn_rontgen.Name = "btn_rontgen";
            this.btn_rontgen.Size = new System.Drawing.Size(205, 34);
            this.btn_rontgen.TabIndex = 20;
            this.btn_rontgen.Text = "Röntgen Sonucu";
            this.btn_rontgen.UseVisualStyleBackColor = true;
            this.btn_rontgen.Click += new System.EventHandler(this.btn_rontgen_Click);
            // 
            // lbl_rontgen
            // 
            this.lbl_rontgen.AutoSize = true;
            this.lbl_rontgen.Location = new System.Drawing.Point(813, 248);
            this.lbl_rontgen.Name = "lbl_rontgen";
            this.lbl_rontgen.Size = new System.Drawing.Size(93, 25);
            this.lbl_rontgen.TabIndex = 19;
            this.lbl_rontgen.Text = "Röntgen";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(716, 276);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(330, 274);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // btn_temizle
            // 
            this.btn_temizle.Location = new System.Drawing.Point(907, 133);
            this.btn_temizle.Name = "btn_temizle";
            this.btn_temizle.Size = new System.Drawing.Size(180, 33);
            this.btn_temizle.TabIndex = 17;
            this.btn_temizle.Text = "Temizle";
            this.btn_temizle.UseVisualStyleBackColor = true;
            this.btn_temizle.Click += new System.EventHandler(this.btn_temizle_Click);
            // 
            // btn_kaydet
            // 
            this.btn_kaydet.Location = new System.Drawing.Point(907, 94);
            this.btn_kaydet.Name = "btn_kaydet";
            this.btn_kaydet.Size = new System.Drawing.Size(180, 33);
            this.btn_kaydet.TabIndex = 16;
            this.btn_kaydet.Text = "Sonucu Kaydet";
            this.btn_kaydet.UseVisualStyleBackColor = true;
            this.btn_kaydet.Click += new System.EventHandler(this.btn_kaydet_Click);
            // 
            // lbl_aciklama
            // 
            this.lbl_aciklama.AutoSize = true;
            this.lbl_aciklama.Location = new System.Drawing.Point(488, 161);
            this.lbl_aciklama.Name = "lbl_aciklama";
            this.lbl_aciklama.Size = new System.Drawing.Size(129, 25);
            this.lbl_aciklama.TabIndex = 15;
            this.lbl_aciklama.Text = "Açıklamalar:";
            // 
            // txt_aciklama
            // 
            this.txt_aciklama.Location = new System.Drawing.Point(623, 155);
            this.txt_aciklama.Name = "txt_aciklama";
            this.txt_aciklama.Size = new System.Drawing.Size(180, 31);
            this.txt_aciklama.TabIndex = 14;
            // 
            // txt_sonuc
            // 
            this.txt_sonuc.Location = new System.Drawing.Point(623, 118);
            this.txt_sonuc.Name = "txt_sonuc";
            this.txt_sonuc.Size = new System.Drawing.Size(180, 31);
            this.txt_sonuc.TabIndex = 13;
            // 
            // cmb_tahlil
            // 
            this.cmb_tahlil.FormattingEnabled = true;
            this.cmb_tahlil.Items.AddRange(new object[] {
            "Kan",
            "Röntgen"});
            this.cmb_tahlil.Location = new System.Drawing.Point(623, 77);
            this.cmb_tahlil.Name = "cmb_tahlil";
            this.cmb_tahlil.Size = new System.Drawing.Size(180, 33);
            this.cmb_tahlil.TabIndex = 12;

            // 
            // lbl_sonuc
            // 
            this.lbl_sonuc.AutoSize = true;
            this.lbl_sonuc.Location = new System.Drawing.Point(488, 124);
            this.lbl_sonuc.Name = "lbl_sonuc";
            this.lbl_sonuc.Size = new System.Drawing.Size(79, 25);
            this.lbl_sonuc.TabIndex = 11;
            this.lbl_sonuc.Text = "Sonuç:";
            // 
            // lbl_sonucTahlil
            // 
            this.lbl_sonucTahlil.AutoSize = true;
            this.lbl_sonucTahlil.Location = new System.Drawing.Point(488, 85);
            this.lbl_sonucTahlil.Name = "lbl_sonucTahlil";
            this.lbl_sonucTahlil.Size = new System.Drawing.Size(64, 25);
            this.lbl_sonucTahlil.TabIndex = 10;
            this.lbl_sonucTahlil.Text = "Tahlil";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(611, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 25);
            this.label4.TabIndex = 9;
            this.label4.Text = "Sonuçlar";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(122, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 25);
            this.label3.TabIndex = 8;
            this.label3.Text = "Hasta Bilgileri";
            // 
            // txt_tahlil
            // 
            this.txt_tahlil.Location = new System.Drawing.Point(163, 161);
            this.txt_tahlil.Name = "txt_tahlil";
            this.txt_tahlil.ReadOnly = true;
            this.txt_tahlil.Size = new System.Drawing.Size(186, 31);
            this.txt_tahlil.TabIndex = 7;
            // 
            // txt_adiSoyadi
            // 
            this.txt_adiSoyadi.Location = new System.Drawing.Point(163, 118);
            this.txt_adiSoyadi.Name = "txt_adiSoyadi";
            this.txt_adiSoyadi.ReadOnly = true;
            this.txt_adiSoyadi.Size = new System.Drawing.Size(186, 31);
            this.txt_adiSoyadi.TabIndex = 6;
            // 
            // txt_tc
            // 
            this.txt_tc.Location = new System.Drawing.Point(163, 79);
            this.txt_tc.Name = "txt_tc";
            this.txt_tc.ReadOnly = true;
            this.txt_tc.Size = new System.Drawing.Size(186, 31);
            this.txt_tc.TabIndex = 5;
            // 
            // lbl_tahlil
            // 
            this.lbl_tahlil.AutoSize = true;
            this.lbl_tahlil.Location = new System.Drawing.Point(18, 167);
            this.lbl_tahlil.Name = "lbl_tahlil";
            this.lbl_tahlil.Size = new System.Drawing.Size(70, 25);
            this.lbl_tahlil.TabIndex = 4;
            this.lbl_tahlil.Text = "Tahlil:";
            // 
            // lbl_adSoyad
            // 
            this.lbl_adSoyad.AutoSize = true;
            this.lbl_adSoyad.Location = new System.Drawing.Point(18, 124);
            this.lbl_adSoyad.Name = "lbl_adSoyad";
            this.lbl_adSoyad.Size = new System.Drawing.Size(121, 25);
            this.lbl_adSoyad.TabIndex = 3;
            this.lbl_adSoyad.Text = "Adı Soyadı:";
            // 
            // lbl_tc
            // 
            this.lbl_tc.AutoSize = true;
            this.lbl_tc.Location = new System.Drawing.Point(18, 85);
            this.lbl_tc.Name = "lbl_tc";
            this.lbl_tc.Size = new System.Drawing.Size(46, 25);
            this.lbl_tc.TabIndex = 2;
            this.lbl_tc.Text = "TC:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(122, 248);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(183, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Bekleyen Tahliller";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(23, 276);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(413, 333);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(51, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(204, 73);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(62, 103);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 42);
            this.label5.TabIndex = 2;
            this.label5.Text = "label5";
            // 
            // labaratuar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1320, 823);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "labaratuar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "labaratuar";
            this.Load += new System.EventHandler(this.labaratuar_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lbl_tahlil;
        private System.Windows.Forms.Label lbl_adSoyad;
        private System.Windows.Forms.Label lbl_tc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_sonucTahlil;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_tahlil;
        private System.Windows.Forms.TextBox txt_adiSoyadi;
        private System.Windows.Forms.TextBox txt_tc;
        private System.Windows.Forms.Label lbl_sonuc;
        private System.Windows.Forms.TextBox txt_sonuc;
        private System.Windows.Forms.ComboBox cmb_tahlil;
        private System.Windows.Forms.Button btn_temizle;
        private System.Windows.Forms.Button btn_kaydet;
        private System.Windows.Forms.Label lbl_aciklama;
        private System.Windows.Forms.TextBox txt_aciklama;
        private System.Windows.Forms.Label lbl_rontgen;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btn_rontgen;
    }
}