namespace deneme2
{
    partial class doktorekrani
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
            this.lbl_klinikAd = new System.Windows.Forms.Label();
            this.lbl_doktorAd = new System.Windows.Forms.Label();
            this.lbl_ad = new System.Windows.Forms.Label();
            this.lbl_soyad = new System.Windows.Forms.Label();
            this.txt_ad = new System.Windows.Forms.TextBox();
            this.txt_sikayet = new System.Windows.Forms.TextBox();
            this.lbl_sikayet = new System.Windows.Forms.Label();
            this.lbl_teshis = new System.Windows.Forms.Label();
            this.lbl_ilac = new System.Windows.Forms.Label();
            this.txt_teshis = new System.Windows.Forms.TextBox();
            this.txt_ilac = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_tahlil = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.lbl_recete = new System.Windows.Forms.Label();
            this.txt_ilacAciklama = new System.Windows.Forms.TextBox();
            this.lbl_ilacAciklama = new System.Windows.Forms.Label();
            this.txt_tc = new System.Windows.Forms.TextBox();
            this.lbl_tc = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btn_tahlilOlustur = new System.Windows.Forms.Button();
            this.btn_muayenyiKaydet = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lbl_sonuclar = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_klinikAd
            // 
            this.lbl_klinikAd.AutoSize = true;
            this.lbl_klinikAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_klinikAd.Location = new System.Drawing.Point(52, 9);
            this.lbl_klinikAd.Name = "lbl_klinikAd";
            this.lbl_klinikAd.Size = new System.Drawing.Size(210, 73);
            this.lbl_klinikAd.TabIndex = 0;
            this.lbl_klinikAd.Text = "Klinik:";
            this.lbl_klinikAd.Click += new System.EventHandler(this.lbl_klinikAd_Click);
            // 
            // lbl_doktorAd
            // 
            this.lbl_doktorAd.AutoSize = true;
            this.lbl_doktorAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_doktorAd.Location = new System.Drawing.Point(58, 101);
            this.lbl_doktorAd.Name = "lbl_doktorAd";
            this.lbl_doktorAd.Size = new System.Drawing.Size(70, 42);
            this.lbl_doktorAd.TabIndex = 1;
            this.lbl_doktorAd.Text = "Dr:";
            this.lbl_doktorAd.Click += new System.EventHandler(this.lbl_doktorAd_Click);
            // 
            // lbl_ad
            // 
            this.lbl_ad.AutoSize = true;
            this.lbl_ad.Location = new System.Drawing.Point(17, 137);
            this.lbl_ad.Name = "lbl_ad";
            this.lbl_ad.Size = new System.Drawing.Size(121, 25);
            this.lbl_ad.TabIndex = 0;
            this.lbl_ad.Text = "Adı Soyadı:";
            // 
            // lbl_soyad
            // 
            this.lbl_soyad.AutoSize = true;
            this.lbl_soyad.Location = new System.Drawing.Point(28, 112);
            this.lbl_soyad.Name = "lbl_soyad";
            this.lbl_soyad.Size = new System.Drawing.Size(0, 25);
            this.lbl_soyad.TabIndex = 1;
            // 
            // txt_ad
            // 
            this.txt_ad.Location = new System.Drawing.Point(158, 131);
            this.txt_ad.Name = "txt_ad";
            this.txt_ad.ReadOnly = true;
            this.txt_ad.Size = new System.Drawing.Size(166, 31);
            this.txt_ad.TabIndex = 2;
            // 
            // txt_sikayet
            // 
            this.txt_sikayet.Location = new System.Drawing.Point(158, 181);
            this.txt_sikayet.Name = "txt_sikayet";
            this.txt_sikayet.Size = new System.Drawing.Size(166, 31);
            this.txt_sikayet.TabIndex = 4;
            // 
            // lbl_sikayet
            // 
            this.lbl_sikayet.AutoSize = true;
            this.lbl_sikayet.Location = new System.Drawing.Point(17, 187);
            this.lbl_sikayet.Name = "lbl_sikayet";
            this.lbl_sikayet.Size = new System.Drawing.Size(94, 25);
            this.lbl_sikayet.TabIndex = 5;
            this.lbl_sikayet.Text = "Şikayeti:";
            // 
            // lbl_teshis
            // 
            this.lbl_teshis.AutoSize = true;
            this.lbl_teshis.Location = new System.Drawing.Point(17, 293);
            this.lbl_teshis.Name = "lbl_teshis";
            this.lbl_teshis.Size = new System.Drawing.Size(82, 25);
            this.lbl_teshis.TabIndex = 7;
            this.lbl_teshis.Text = "Teşhis:";
            // 
            // lbl_ilac
            // 
            this.lbl_ilac.AutoSize = true;
            this.lbl_ilac.Location = new System.Drawing.Point(17, 427);
            this.lbl_ilac.Name = "lbl_ilac";
            this.lbl_ilac.Size = new System.Drawing.Size(75, 25);
            this.lbl_ilac.TabIndex = 8;
            this.lbl_ilac.Text = "İlaçlar:";
            // 
            // txt_teshis
            // 
            this.txt_teshis.Location = new System.Drawing.Point(158, 287);
            this.txt_teshis.Name = "txt_teshis";
            this.txt_teshis.Size = new System.Drawing.Size(166, 31);
            this.txt_teshis.TabIndex = 9;
            // 
            // txt_ilac
            // 
            this.txt_ilac.Location = new System.Drawing.Point(158, 421);
            this.txt_ilac.Name = "txt_ilac";
            this.txt_ilac.Size = new System.Drawing.Size(166, 31);
            this.txt_ilac.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(94, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 25);
            this.label1.TabIndex = 11;
            this.label1.Text = "Hasta Bilgileri";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(85, 247);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(177, 25);
            this.label2.TabIndex = 12;
            this.label2.Text = "Muayene Bilgileri";
            // 
            // lbl_tahlil
            // 
            this.lbl_tahlil.AutoSize = true;
            this.lbl_tahlil.Location = new System.Drawing.Point(17, 334);
            this.lbl_tahlil.Name = "lbl_tahlil";
            this.lbl_tahlil.Size = new System.Drawing.Size(70, 25);
            this.lbl_tahlil.TabIndex = 13;
            this.lbl_tahlil.Text = "Tahlil:";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Röntgen",
            "Kan tahlili"});
            this.comboBox1.Location = new System.Drawing.Point(158, 326);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(166, 33);
            this.comboBox1.TabIndex = 14;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.dataGridView2);
            this.groupBox1.Controls.Add(this.lbl_recete);
            this.groupBox1.Controls.Add(this.txt_ilacAciklama);
            this.groupBox1.Controls.Add(this.lbl_ilacAciklama);
            this.groupBox1.Controls.Add(this.txt_tc);
            this.groupBox1.Controls.Add(this.lbl_tc);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.btn_tahlilOlustur);
            this.groupBox1.Controls.Add(this.btn_muayenyiKaydet);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Controls.Add(this.lbl_sonuclar);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.lbl_tahlil);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txt_ilac);
            this.groupBox1.Controls.Add(this.txt_teshis);
            this.groupBox1.Controls.Add(this.lbl_ilac);
            this.groupBox1.Controls.Add(this.lbl_teshis);
            this.groupBox1.Controls.Add(this.lbl_sikayet);
            this.groupBox1.Controls.Add(this.txt_sikayet);
            this.groupBox1.Controls.Add(this.txt_ad);
            this.groupBox1.Controls.Add(this.lbl_soyad);
            this.groupBox1.Controls.Add(this.lbl_ad);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(65, 146);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1230, 602);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(569, 326);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 25);
            this.label4.TabIndex = 29;
            this.label4.Text = "Sonuçlar";
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(418, 351);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(413, 181);
            this.dataGridView2.TabIndex = 28;
            this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // lbl_recete
            // 
            this.lbl_recete.AutoSize = true;
            this.lbl_recete.Location = new System.Drawing.Point(117, 382);
            this.lbl_recete.Name = "lbl_recete";
            this.lbl_recete.Size = new System.Drawing.Size(80, 25);
            this.lbl_recete.TabIndex = 27;
            this.lbl_recete.Text = "Reçete";
            // 
            // txt_ilacAciklama
            // 
            this.txt_ilacAciklama.Location = new System.Drawing.Point(158, 459);
            this.txt_ilacAciklama.Name = "txt_ilacAciklama";
            this.txt_ilacAciklama.Size = new System.Drawing.Size(166, 31);
            this.txt_ilacAciklama.TabIndex = 26;
            // 
            // lbl_ilacAciklama
            // 
            this.lbl_ilacAciklama.AutoSize = true;
            this.lbl_ilacAciklama.Location = new System.Drawing.Point(17, 465);
            this.lbl_ilacAciklama.Name = "lbl_ilacAciklama";
            this.lbl_ilacAciklama.Size = new System.Drawing.Size(129, 25);
            this.lbl_ilacAciklama.TabIndex = 25;
            this.lbl_ilacAciklama.Text = "Açıklamalar:";
            // 
            // txt_tc
            // 
            this.txt_tc.Location = new System.Drawing.Point(158, 84);
            this.txt_tc.Name = "txt_tc";
            this.txt_tc.ReadOnly = true;
            this.txt_tc.Size = new System.Drawing.Size(166, 31);
            this.txt_tc.TabIndex = 24;
            // 
            // lbl_tc
            // 
            this.lbl_tc.AutoSize = true;
            this.lbl_tc.Location = new System.Drawing.Point(17, 90);
            this.lbl_tc.Name = "lbl_tc";
            this.lbl_tc.Size = new System.Drawing.Size(42, 25);
            this.lbl_tc.TabIndex = 23;
            this.lbl_tc.Text = "Tc:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(22, 550);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(196, 34);
            this.button1.TabIndex = 22;
            this.button1.Text = "Reçete Oluştur";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(224, 511);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(173, 33);
            this.button3.TabIndex = 21;
            this.button3.Text = "Tahlil Sonuçları";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btn_tahlilOlustur
            // 
            this.btn_tahlilOlustur.Location = new System.Drawing.Point(63, 511);
            this.btn_tahlilOlustur.Name = "btn_tahlilOlustur";
            this.btn_tahlilOlustur.Size = new System.Drawing.Size(155, 33);
            this.btn_tahlilOlustur.TabIndex = 20;
            this.btn_tahlilOlustur.Text = "Tahlil İste";
            this.btn_tahlilOlustur.UseVisualStyleBackColor = true;
            this.btn_tahlilOlustur.Click += new System.EventHandler(this.btn_tahlilOlustur_Click);
            // 
            // btn_muayenyiKaydet
            // 
            this.btn_muayenyiKaydet.Location = new System.Drawing.Point(224, 550);
            this.btn_muayenyiKaydet.Name = "btn_muayenyiKaydet";
            this.btn_muayenyiKaydet.Size = new System.Drawing.Size(216, 34);
            this.btn_muayenyiKaydet.TabIndex = 19;
            this.btn_muayenyiKaydet.Text = "Muayeneyi Kaydet";
            this.btn_muayenyiKaydet.UseVisualStyleBackColor = true;
            this.btn_muayenyiKaydet.Click += new System.EventHandler(this.btn_randevulariListeli_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(976, 159);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 25);
            this.label3.TabIndex = 18;
            this.label3.Text = "Röntgen";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(871, 187);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(303, 303);
            this.pictureBox1.TabIndex = 17;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(418, 121);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(413, 151);
            this.dataGridView1.TabIndex = 16;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick_1);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // lbl_sonuclar
            // 
            this.lbl_sonuclar.AutoSize = true;
            this.lbl_sonuclar.Location = new System.Drawing.Point(559, 93);
            this.lbl_sonuclar.Name = "lbl_sonuclar";
            this.lbl_sonuclar.Size = new System.Drawing.Size(122, 25);
            this.lbl_sonuclar.TabIndex = 15;
            this.lbl_sonuclar.Text = "Randevular";
            // 
            // doktorekrani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1357, 816);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lbl_doktorAd);
            this.Controls.Add(this.lbl_klinikAd);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "doktorekrani";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Doktor";
            this.Load += new System.EventHandler(this.doktorekrani_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_klinikAd;
        private System.Windows.Forms.Label lbl_doktorAd;
        private System.Windows.Forms.Label lbl_ad;
        private System.Windows.Forms.Label lbl_soyad;
        private System.Windows.Forms.TextBox txt_ad;
        private System.Windows.Forms.TextBox txt_sikayet;
        private System.Windows.Forms.Label lbl_sikayet;
        private System.Windows.Forms.Label lbl_teshis;
        private System.Windows.Forms.Label lbl_ilac;
        private System.Windows.Forms.TextBox txt_teshis;
        private System.Windows.Forms.TextBox txt_ilac;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_tahlil;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lbl_sonuclar;
        private System.Windows.Forms.Button btn_tahlilOlustur;
        private System.Windows.Forms.Button btn_muayenyiKaydet;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txt_tc;
        private System.Windows.Forms.Label lbl_tc;
        private System.Windows.Forms.TextBox txt_ilacAciklama;
        private System.Windows.Forms.Label lbl_ilacAciklama;
        private System.Windows.Forms.Label lbl_recete;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridView2;
    }
}